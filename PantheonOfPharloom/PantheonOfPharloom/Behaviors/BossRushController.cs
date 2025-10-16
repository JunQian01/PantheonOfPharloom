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
    class UserState
    {
        // log user state at the start
        public string Scene { get; init; }

        public string Marker { get; init; }

        public HeroItemsState Items { get; init; }
    }
    public class BossRushController : MonoBehaviour
    {

        private List<Encounter> _encounters;

        private int _encounterIndex = -1;

        private bool _isActive = false;
        // we will always only have one of these
        public static BossRushController Instance;

        private readonly bool _debug = true;
        public bool AllowUI => !_isActive || _debug;
        public bool IsActive => _isActive;

        private UserState _userState = null;

        public Encounter CurrentEncounter => _encounters[_encounterIndex];
        public Encounter NextEncounter => _encounters[_encounterIndex + 1];

        void Awake()
        {
            Instance = this;

        }

        public static Dictionary<string, bool> _playerDataBools = new Dictionary<string, bool>();

        private static HashSet<string> _excludeList = new HashSet<string>()
        {
            //abilities
            "hasDash",
            "hasBrolly",
            "hasSuperJump",
            "HasSeenEvaHeal",
            "hasHarpoonDash",
            "hasChargeSlash",
            "hasNeedolin",
            "hasWalljump",
            "hasDoubleJump",
            "hasNeedolinMemoryPowerup",

            //uppgrades
            "HasBoundCrestUpgrader",
            "UnlockedExtraBlueSlot",
            "UnlockedExtraYellowSlot",


            //maps
            "UnlockedFastTravel",
            "UnlockedFastTravelTeleport",
            "hasQuill",
            "mapAllRooms",
            "HasAllMaps",

            //lore
            "HasWhiteFlower",
        };
        static void PatchPlayerData()
        {
            _playerDataBools = new Dictionary<string, bool>();
            var bool_names = typeof(PlayerData).GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Select(x => x.Name).Where(x => !_excludeList.Contains(x));

            foreach (var name in bool_names)
            {
                _playerDataBools[name] = PlayerData.instance.GetBool(name);
                PlayerData.instance.SetBool(name, name.StartsWith("encountered", StringComparison.InvariantCulture));
            }
        }

        static void RestorePlayerData()
        {
            if (PlayerData.instance is null) return;
            foreach (var (k, v) in _playerDataBools)
            {
                PlayerData.instance.SetBool(k, v);
            }
        }
        void RestoreUserState()
        {
            PlayerData.instance.tempRespawnScene = _userState.Scene;
            PlayerData.instance.tempRespawnMarker = _userState.Marker;
            _userState.Items.Apply(HeroController.instance);
            ExplorerCore.Log($"restoring state and stuff: {PlayerData.instance.tempRespawnScene}, {PlayerData.instance.tempRespawnMarker}");
        }
        void OnHornetDeath()
        {
            if (_userState is not null)
            {
                RestoreUserState();
            }
            _encounters[_encounterIndex].OnExit();
            GameManager.instance.OnFinishedSceneTransition -= OnNewEncounterLoad;
            Reset();
        }
        public static void SetupNewSequence(List<Encounter> encounters, bool transition, bool recordState = true)
        {
            if (encounters.Count == 0)
            {
                ExplorerCore.LogError("Cannot start boss rush with 0 encounters.");
                return;
            }
            if (Instance._isActive)
            {
                Instance.Reset();
                
                //ExplorerCore.LogError("Active sequence already exists, thsi should not happen...");
                //return;
            }
            if (recordState)
            {
                ExplorerCore.Log($"recording: {PlayerData.instance.respawnScene}, {PlayerData.instance.respawnMarkerName}");
                
                Instance._userState = new UserState
                {
                    Scene = SceneManager.GetActiveScene().name,
                    Marker = PlayerData.instance.respawnMarkerName,
                    Items = HeroItemsState.Record(HeroController.instance)
                };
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

        void BeginBossRushCompletion(float delay, IEnumerator finishCallback)
        {
            ExplorerCore.Log("Completed boss rush!");
            if (_userState is not null)
            {
                RestoreUserState();
            }
            GameManager.instance.GetRespawnInfo(out var scene, out var marker);
            StartTransitionWithCoroutine(new GameManager.SceneLoadInfo
            {
                SceneName = scene,
                EntryGateName = marker,
                PreventCameraFadeOut = true,
                AlwaysUnloadUnusedAssets = true,
            }, delay, finishCallback);
        }
        void NextBoss()
        {
            if (_encounterIndex >= 0)
            {
                CurrentEncounter.OnExit?.Invoke();
            }
            _encounterIndex++;

            ExplorerCore.Log("calling NextBoss.");
            if (_encounterIndex == _encounters.Count)
            {
                IEnumerator SceneAfterFinish()
                {
                    _encounters[_encounterIndex - 1].AfterExit?.Invoke();
                    Reset();
                    yield return null;
                    //yield return new WaitForSeconds(1f);
                    //Fireworks.CreateFirework(HeroController.instance.gameObject.transform.position, 5f, Color.red);
                    ExplorerCore.Log("created fireworks");
                }
                ExplorerCore.Log("end reached");
                BeginBossRushCompletion(_encounters[_encounterIndex - 1].TransitionDelay, SceneAfterFinish());
                return;
            }
            var encounter = _encounters[_encounterIndex];
            // Before encounter
            encounter.BeforeEnter?.Invoke();

            ExplorerCore.Log($"Starting next boss scene: {encounter.SceneInfo}");
            StartTransitionWithCallback(encounter.SceneInfo, _encounterIndex == 0 ? 0.0f : _encounters[_encounterIndex - 1].TransitionDelay, OnNewEncounterLoad);
        }

        void TransitionFromBench()
        {
            CurrentEncounter.OnExit?.Invoke();
            _encounterIndex++;
            var encounter = _encounters[_encounterIndex];
            encounter.BeforeEnter?.Invoke();
            StartTransitionWithCallback(encounter.SceneInfo, doTransition: false, callback: OnNewEncounterLoad);
        }
        void PatchBadStates()
        {
            GameManager.instance.SetTimeScale(1.0f);
            GameCameras.instance.hudCamera.transform.Find("In-game/Anchor TL/Hud Canvas Offset/Hud Canvas").gameObject.LocateMyFSM("Slide Out").SendEvent("IN");
        }

        void OnNewEncounterLoad()
        {
            ExplorerCore.Log("Encounter loaded...");
            if (_encounterIndex > 0)
            {
                _encounters[_encounterIndex - 1].AfterExit?.Invoke();
            }
            CurrentEncounter.AfterEnter?.Invoke();

            // patch timescale
            PatchBadStates();
            GameObject root_go = Instantiate(new GameObject("BossRushController"));
            IEncounterCompletedNotification notification = EncounterCompletionRegistry.AddEncounterCompletion(root_go, CurrentEncounter);

            if (notification is BenchTransitionNotification bench_notif)
            {
                bench_notif.nextScene = NextEncounter.SceneInfo.SceneName;
                bench_notif.nextGate = NextEncounter.SceneInfo.EntryGateName;
                notification.OnEncounterCompleted += () =>
                {
                    ExplorerCore.Log("Transitioning from bench....");
                    TransitionFromBench();
                };
            }
            else
            {
                // some type of boss encounter
                //patch all transition points
                IEnumerator PatchTransition()
                {
                    yield return new WaitForSeconds(0.5f);
                    var points = TransitionPoint.TransitionPoints;

                    foreach (var point in points)
                    {
                        yield return new WaitUntil(() => !point.isTransitionWaiting);
                        point.activated = false;
                        point.collider.isTrigger = false;
                        ExplorerCore.Log($"patched transition: {point}");
                    }
                }

                GameManager.instance.StartCoroutine(PatchTransition());


                notification.OnEncounterCompleted += () =>
                {

                    ExplorerCore.Log("calling current encounte exit....");
                    NextBoss();
                };
            }
        }
        
        void StartTransitionWithCallback(GameManager.SceneLoadInfo info, float delay = 0.0f, Action callback = null, bool doTransition = true)
        {
            void Wrapper()
            {
                GameManager.instance.OnFinishedSceneTransition -= Wrapper;
                callback?.Invoke();
                HeroController.instance.acceptingInput = true;
            }
            if (doTransition)
            {
                StartCoroutine(DoTransition(info, delay));
            }
            GameManager.instance.OnFinishedSceneTransition += Wrapper;
        }
        void StartTransitionWithCoroutine(GameManager.SceneLoadInfo info, float delay = 0.0f, IEnumerator callback = null)
        {
            void Wrapper()
            {
                GameManager.instance.OnFinishedSceneTransition -= Wrapper;
                if (callback is not null)
                {
                    GameManager.instance.StartCoroutine(callback);
                }
                HeroController.instance.acceptingInput = true;
            }
            StartCoroutine(DoTransition(info, delay));
            GameManager.instance.OnFinishedSceneTransition += Wrapper;
        }
        IEnumerator DoTransition(GameManager.SceneLoadInfo info, float delay = 0.0f)
        {
            yield return new WaitForSeconds(delay);
            ScreenFaderUtils.Fade(ScreenFaderUtils.GetColour(), Color.black, 1.5f);
            yield return new WaitForSeconds(1.5f);
            yield return new WaitUntil(() => !GameManager.instance.IsInSceneTransition && !GameManager.instance.IsLoadingSceneTransition);
            HeroController.instance.acceptingInput = false;
            GameManager.instance.BeginSceneTransition(info);
        }

        void OnDestroy()
        {
            Instance = null;
        }

        public void Reset(bool patch = true)
        {
            _encounterIndex = -1;
            _encounters = null;
            _isActive = false;
            if (patch)
            {
                RestorePlayerData();
                HeroController.instance.OnDeath -= OnHornetDeath;
                GameManager.instance.OnFinishedEnteringScene -= OnNewEncounterLoad;
            }
        }
    }
}