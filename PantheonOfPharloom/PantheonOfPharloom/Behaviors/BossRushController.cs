using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using HutongGames.PlayMaker.Actions;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SceneManagement;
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
        "UnlockedFastTravel",
        "UnlockedFastTravelTeleport",
        "hasNeedolinMemoryPowerup",
        "hasNeedolin",
        "mapAllRooms",
        "HasAllMaps"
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
            IEnumerator BeginCompletionEvent()
            {
                ExplorerCore.Log("Completed boss rush!");
                GameManager.instance.GetRespawnInfo(out var scene, out var marker);
                yield return DoTransition(new GameManager.SceneLoadInfo
                {
                    SceneName = scene,
                    EntryGateName = marker,
                    PreventCameraFadeOut = true,
                    AlwaysUnloadUnusedAssets = true,
                }, 3f);
                Reset();
                yield return new WaitForSeconds(1f);
                Fireworks.CreateFirework(HeroController.instance.gameObject.transform.position, 5f, Color.red);
            }

            StartCoroutine(BeginCompletionEvent());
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
            encounter.BeforeEnter?.Invoke();

            ExplorerCore.Log($"Starting next boss scene: {encounter.SceneInfo}");
            StartCoroutine(DoTransition(encounter.SceneInfo, _encounterIndex == 0? 0.0f : 3.0f));
            GameManager.instance.OnFinishedSceneTransition += OnNewEncounterLoad;
        }
        void PatchBadStates()
        {
            GameManager.instance.SetTimeScale(1.0f);
            GameCameras.instance.hudCamera.transform.Find("In-game/Anchor TL/Hud Canvas Offset/Hud Canvas").gameObject.LocateMyFSM("Slide Out").SendEvent("IN");
        }

        void OnNewEncounterLoad()
        {
            ExplorerCore.Log("Encounter loaded...");
            CurrentEncounter.Value.AfterEnter?.Invoke();

            // patch timescale
            PatchBadStates();

            var wave_parent = GameObjectUtil.FindGameObjectFromScene("Black Thread States/Normal World/Battle Scene/Wave 1")?.gameObject;
            if (wave_parent != null)
            {
                wave_parent.SetActive(true);
            }

            var boss_paths = CurrentEncounter.Value.BossPathFromRoot;


            void GoToNext()
            {
                CurrentEncounter.Value.OnExit();
                NextBoss();
            }

            HealthManager[] bosses = new HealthManager[0];
            GameObject root_go = null;
            if (boss_paths.Length == 0)
            {
                var manual_hm = GameObject.FindObjectsByType<HealthManager>(FindObjectsSortMode.None).OrderByDescending(x => x.hp).GroupBy(x => x.hp).FirstOrDefault();
                if (manual_hm == null)
                {
                    ExplorerCore.LogError("Coould not find boss just by using manually");
                    GameManager.instance.OnFinishedSceneTransition -= OnNewEncounterLoad;
                    return;
                }
                bosses = manual_hm.ToArray();
                root_go = bosses[0].transform.parent.gameObject;
                foreach(var boss in bosses)
                {
                    ExplorerCore.Log($"Found boss {boss}");
                }
            }
            else
            {
                root_go = GameObjectUtil.FindGameObjectFromScene(StringUtils.GetLongestCommonPath(boss_paths));
                ExplorerCore.Log(root_go);
                bosses = boss_paths.Select(x => GameObjectUtil.FindGameObjectFromScene(x).GetComponent<HealthManager>()).ToArray();
                ExplorerCore.Log(bosses.Length);
            }

            IEncounterCompletedNotification notification = null;
            if (CurrentEncounter.Value.SpecialDeath)
            {
                var zero_hp = root_go.AddComponent<NotifyFromZeroHp>();
                zero_hp.bosses = bosses;
                notification = zero_hp;
            }
            else
            {
                var death_event = root_go.AddComponent<NotifyFromDeathEvent>();
                death_event.bosses = bosses;
                death_event.bossesLeft = bosses.Length;
                notification = death_event;
            }

            notification.OnEncounterCompleted += GoToNext;
            GameManager.instance.OnFinishedSceneTransition -= OnNewEncounterLoad;
        }
        IEnumerator DoTransition(GameManager.SceneLoadInfo info, float delay = 0.0f)
        {
            yield return new WaitForSecondsRealtime(delay);
            ScreenFaderUtils.Fade(ScreenFaderUtils.GetColour(), Color.black, 1.5f);
            yield return new WaitForSecondsRealtime(1.5f);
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