using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using HutongGames.PlayMaker.Actions;
using JetBrains.Annotations;
using UnityEngine;
using UnityExplorer;

namespace PantheonOfPharloom
{
    public class BossRushController : MonoBehaviour
    {

        private List<Encounter> _encounters;

        private int _encounterIndex = -1;

        private bool _isActive = false;
        // we will always only have one of these
        public static BossRushController Instance;

        public bool IsActive => _isActive;

        public Encounter? CurrentEncounter => _encounterIndex < _encounters.Count ? _encounters[_encounterIndex] : null;

        void Awake()
        {
            Instance = this;

        }

        public static Dictionary<string, bool> _playerDataBools;

        private static HashSet<string> _excludeList = new HashSet<string>()
        {
            "hasDash",
            "hasChargeSlash",
            "HasBoundCrestUpgrader",
            "UnlockedExtraBlueSlot",
            "UnlockedExtraYellowSlot",
            "HasWhiteFlower",
            "hasWalljump",
            "hasDoubleJump",
            "hasBrolly",
            "hasSuperJump",
            "HasSeenEvaHeal",
            "hasHarpoonDash",
            "hasQuill",
            "hasNeedolin",
        };
        static void PatchPlayerData()
        {
            _playerDataBools = new Dictionary<string, bool>();
            var bool_names = typeof(PlayerData).GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Select(x => x.Name).Where(x => !_excludeList.Contains(x));

            foreach (var name in bool_names)
            {
                _playerDataBools[name] = PlayerData.instance.GetBool(name);
                PlayerData.instance.SetBool(name, false);
            }
        }

        static void RestorePlayerData()
        {
            foreach (var (k, v) in _playerDataBools)
            {
                PlayerData.instance.SetBool(k, v);
            }
        }
        void OnHornetDeath()
        {
            _encounters[_encounterIndex].OnExit();
            GameManager.instance.OnFinishedSceneTransition -= OnNewEncounterLoad;
            Reset();
        }
        public static void SetupNewSequence(List<Encounter> encounters, bool transition)
        {
            if (Instance._isActive)
            {
                Instance.Reset();
                
                //ExplorerCore.LogError("Active sequence already exists, thsi should not happen...");
                //return;
            }
            ExplorerCore.Log($"Starting new boss sequence of length {encounters.Count}");
            HeroController.instance.OnDeath += Instance.OnHornetDeath;
            Instance._encounters = encounters;
            Instance._isActive = true;
            PatchPlayerData();
            if (transition)
            {
                Instance.NextBoss();
            }
        }

        void BeginBossRushCompletion()
        {
            ExplorerCore.Log("Completed boss rush!");
            StartCoroutine(DoTransition(new GameManager.SceneLoadInfo()
            {
                SceneName = PlayerData.instance.respawnScene,
            }, 3.0f));
            Reset();
        }
        void NextBoss()
        {
            _encounterIndex++;

            if (_encounterIndex == _encounters.Count)
            {
                BeginBossRushCompletion();
                return;
            }
            var encounter = _encounters[_encounterIndex];
            // Before encounter
            encounter.OnEnter();

            ExplorerCore.Log($"Starting next boss scene: {encounter.SceneInfo}");
            StartCoroutine(DoTransition(encounter.SceneInfo, _encounterIndex == 0? 0.0f : 3.0f));
            GameManager.instance.OnFinishedSceneTransition += OnNewEncounterLoad;
        }
        void OnNewEncounterLoad()
        {
            ExplorerCore.Log("Encounter loaded...");
            // patch 
            
            var wave_parent = GameObjectUtil.FindGameObjectFromScene("Black Thread States/Normal World/Battle Scene/Wave 1")?.gameObject;
            if (wave_parent != null)
            {
                wave_parent.SetActive(true);
            }

            IEnumerator WaitThenFindBoss()
            {
                yield return new WaitForSeconds(1f);
                var boss = GameObjectUtil.FindGameObjectFromScene(CurrentEncounter.Value.BossPathFromRoot);
                if (boss == null)
                {
                    ExplorerCore.LogError("FAiled to find boss in scene.....");
                }
                else
                {
                    boss.AddComponent<EncounterController>().OnEncounterCompleted += () =>
                    {
                        
                        NextBoss();
                    };
                    ExplorerCore.Log("Added encounter controller...");
                }
                GameManager.instance.OnFinishedSceneTransition -= OnNewEncounterLoad;
            }
            StartCoroutine(WaitThenFindBoss());
        }
        IEnumerator DoTransition(GameManager.SceneLoadInfo info, float delay = 0.0f)
        {
            yield return new WaitForSeconds(delay);
            ScreenFaderUtils.Fade(ScreenFaderUtils.GetColour(), Color.black, 1.5f);
            yield return new WaitForSeconds(1.5f);
            GameManager.instance.BeginSceneTransition(info);
        }

        void OnDestroy()
        {
            Instance = null;
        }

        void Reset()
        {
            RestorePlayerData();
            _encounterIndex = -1;
            _encounters = null;
            _isActive = false;
            HeroController.instance.OnDeath -= OnHornetDeath;
            GameManager.instance.OnFinishedEnteringScene -= OnNewEncounterLoad;
        }
    }
}