using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using HutongGames.PlayMaker.Actions;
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

        void OnHornetDeath()
        {
            _encounters[_encounterIndex].OnExit();
            Reset();
        }
        public static void SetupNewSequence(List<Encounter> encounters, bool transition)
        {
            ExplorerCore.Log($"Starting new boss sequence of length {encounters.Count}");
            HeroController.instance.OnDeath += Instance.OnHornetDeath;
            Instance._encounters = encounters;
            Instance._isActive = true;
            if (transition)
            {
                Instance.NextBoss();
            }
        }

        void BeginBossRushCompletion()
        {
            ExplorerCore.Log("Completed boss rush!");
            GameManager.instance.BeginSceneTransition(new GameManager.SceneLoadInfo
            {
                SceneName = PlayerData.instance.respawnScene,
            });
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

            ExplorerCore.Log($"Starting next boss scene: {_encounters[_encounterIndex].SceneInfo.SceneName}");
            StartCoroutine(DoTransition());
        }
        void OnNewEncounterLoad()
        {
            ExplorerCore.Log("Encounter loaded...");
            var boss_scene_object = GameObject.Find("Boss Scene");
            if (boss_scene_object != null)
            {
                var encounter_controller = boss_scene_object.AddComponent<EncounterController>();
                ExplorerCore.Log($"added component to boss scene: {encounter_controller}");
                encounter_controller.OnEncounterCompleted += () =>
                {
                    ExplorerCore.Log("Encountered completed...");
                    Instance.NextBoss();
                };
                GameManager.instance.OnFinishedSceneTransition -= OnNewEncounterLoad;
            }

        }
        IEnumerator DoTransition()
        {
            yield return null;
            var encounter = _encounters[_encounterIndex];
            // Before encounter
            encounter.OnEnter();

            GameManager.instance.OnFinishedSceneTransition += OnNewEncounterLoad;
            GameManager.instance.BeginSceneTransition(encounter.SceneInfo);
        }

        void OnDestroy()
        {
            Instance = null;
        }

        void Reset()
        {
            _encounterIndex = -1;
            _encounters = null;
            _isActive = false;
            HeroController.instance.OnDeath -= OnHornetDeath;
        }
    }
}