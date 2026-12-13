using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using GenericVariableExtension;
using HutongGames.PlayMaker.Actions;
using JetBrains.Annotations;
using MonoMod.RuntimeDetour;
using PantheonOfPharloom.Game;
using PantheonOfPharloom.Game.Encounters;
using UnityEngine;
using UnityEngine.SceneManagement;


namespace PantheonOfPharloom
{
    class UserState
    {
        // log user state at the start
        public string Scene { get; init; }

        public string Marker { get; init; }

        public HeroItemsState Items { get; init; }
    }

    public static class FadeSceneInHook
    {

        private static Hook _hook;
        private static bool _enabled = true;

        public static void Init()
        {
            // Replace `YourClass` with the actual class containing FadeSceneIn
            var method = typeof(GameManager).GetMethod("FadeSceneIn", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
            _hook = new Hook(method, FadeSceneInDetour);
        }

        public static void SetEnabled(bool enabled)
        {
            _enabled = enabled;
        }

        private static void FadeSceneInDetour(Action<GameManager> orig, GameManager self)
        {
            if (!_enabled)
            {
                orig(self);
                PopLogger.Log("[FadeSceneInHook] Forcing fade-in.");
                return;
            }

            PopLogger.Log("[FadeSceneInHook] Skipping fade-in.");
        }

        public static void ForceCall()
        {
            SetEnabled(false);
            GameManager.instance.FadeSceneIn();
            SetEnabled(true);
        }

        public static void Unload()
        {
            _hook?.Dispose();
            _hook = null;
        }
    }
    public class BossRushController : MonoBehaviour
    {

        // maybe make this a config later...

        private BossRushSequence _sequence;
        private EncounterBase _currentEncounterComponent;


        private bool _isActive = false;
        // we will always only have one of these
        public static BossRushController Instance;

#if DEBUG
        private readonly bool _debug = true;
#else
        private readonly bool _debug = false;
#endif

        public bool AllowUI => !_isActive || _debug;
        public bool IsActive => _isActive;

        private UserState _userState = null;

        public EncounterDefinition CurrentEncounter => _sequence.Current();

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

            // other
            "completedTutorial",
            "SeenBindPrompt",
            "seenDreamNailPrompt",
            "SeenToolGetPrompt",
            "SeenToolWeaponGetPrompt",
            "SeenToolEquipPrompt",
            "SeenToolUsePrompt",

            //tools
            "LightningToolToggle"
        };
        static void PatchPlayerData()
        {
            _playerDataBools = new Dictionary<string, bool>();
            var bool_names = typeof(PlayerData).GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Select(x => x.Name).Where(x => !_excludeList.Contains(x)).ToArray();

            // A rush that was abandoned (e.g. quit to the menu mid-fight) can leave snapshots behind.
            // Undo them first so the snapshot below records the player's real values.
            CacheUtils.RestoreAll();
            CacheUtils.CachePlayerDataBools(bool_names);
            foreach (var name in bool_names)
            {
                if (name == nameof(PlayerData.visitedGreymoor) || name == nameof(PlayerData.visitedCoral)) continue;
                _playerDataBools[name] = PlayerData.instance.GetBool(name);
                PlayerData.instance.SetBool(name, name.StartsWith("encountered", StringComparison.InvariantCulture));
            }
        }

        static void RestorePlayerData()
        {
            if (PlayerData.instance is null) return;
            // Not just one snapshot: when the hero dies inside an encounter that cached its own
            // flags, that encounter's snapshot sits on top of the global one and no teardown runs
            // for it, so undoing a single entry would leave the global patch applied.
            CacheUtils.RestoreAll();
            PopLogger.Log("Restored player data");
        }
        void RestoreSpawnScene()
        {
            PlayerData.instance.respawnScene = _userState.Scene;
            PlayerData.instance.respawnMarkerName = _userState.Marker;
            PlayerData.instance.tempRespawnScene = "";
            PlayerData.instance.tempRespawnMarker = "";
            PopLogger.Log($"restoring scene and stuff: {PlayerData.instance.respawnScene}, {PlayerData.instance.respawnMarkerName}, {PlayerData.instance.tempRespawnScene}, {PlayerData.instance.tempRespawnMarker}");
        }

        void AfterDeathOrCompletion()
        {
            if (_sequence is null)
            {
                PopLogger.LogError("Sequence was null here should never happen");
            }
            _sequence.Cleanup?.Invoke();
            // we always do these on death or completion
            Reset();
            // for some reason you need to do this again.....
            PlayerData.instance.respawnScene = _userState.Scene;
            PlayerData.instance.respawnMarkerName = _userState.Marker;

            PopLogger.Log($"Setting after death or completion: {PlayerData.instance.respawnScene}, {PlayerData.instance.respawnMarkerName}");
            _userState.Items.Apply(HeroController.instance);
        }
        void OnHornetDeath()
        {
            if (_userState is not null)
            {
                RestoreSpawnScene();
            }
            _currentEncounterComponent?.OnPlayerExit();
            GameManager.instance.OnFinishedEnteringScene -= OnNewEncounterLoad;

            RestorePlayerData();
            void Once()
            {
                GameManager.instance.OnFinishedEnteringScene -= Once;
                PopLogger.Log("called once...");
                AfterDeathOrCompletion();

                //restore cocoon
                if (!string.IsNullOrEmpty(PlayerData.instance.HeroCorpseScene))
                {
                    HeroController.instance.CocoonBroken();
                    EventRegister.SendEvent(EventRegisterEvents.BreakHeroCorpse, null);
                }
            }
            GameManager.instance.OnFinishedEnteringScene += Once;
        }
        public static void SetupNewSequence(List<EncounterDefinition> encounters, bool transition, bool recordState = true, Action beforeEncounter = null, Action cleanup = null)
        {
            if (encounters.Count == 0)
            {
                PopLogger.LogError("Cannot start boss rush with 0 encounters.");
                return;
            }
            if (Instance._isActive)
            {
                Instance.Reset();

                PopLogger.LogError("Active sequence already exists, thsi should not happen...");
                //return;
            }
            if (recordState)
            {
                PopLogger.Log($"recording: {PlayerData.instance.respawnScene}, {PlayerData.instance.respawnMarkerName}");

                Instance._userState = new UserState
                {
                    Scene = PlayerData.instance.respawnScene,
                    Marker = PlayerData.instance.respawnMarkerName,
                    Items = HeroItemsState.Record(HeroController.instance)
                };
            }
            PopLogger.Log($"Starting new boss sequence of length {encounters.Count}");
            HeroController.instance.OnDeath += Instance.OnHornetDeath;
            Instance._sequence = new BossRushSequence(encounters, beforeEncounter: beforeEncounter, cleanup: cleanup);
            Instance._isActive = true;
            PatchPlayerData();
            FadeSceneInHook.Init();
            FadeSceneInHook.SetEnabled(true);

            if (transition)
            {
                Instance.NextBoss();
            }
        }

        void BeginBossRushCompletion(float delay)
        {
            PopLogger.Log("end reached");
            PopLogger.Log("Completed boss rush!");

            _currentEncounterComponent?.OnPlayerExit();
            RestorePlayerData();

            IEnumerator SceneAfterFinish()
            {
                _sequence.Previous().TeardownAfterExit?.Invoke();
                AfterDeathOrCompletion();
                yield return null;
                //yield return new WaitForSeconds(1f);
                //Fireworks.CreateFirework(HeroController.instance.gameObject.transform.position, 5f, Color.red);
                PopLogger.Log("created fireworks");
            }

            FadeSceneInHook.SetEnabled(false);
            if (_userState is not null)
            {
                RestoreSpawnScene();
            }
            GameManager.instance.GetRespawnInfo(out var scene, out var marker);
            StartTransitionWithCoroutine(new GameManager.SceneLoadInfo
            {
                SceneName = scene,
                EntryGateName = marker,
                PreventCameraFadeOut = true,
                AlwaysUnloadUnusedAssets = true,
            }, delay, SceneAfterFinish(), () =>
            {
                GameManager.instance.RespawningHero = true;
            });
        }
        void NextBoss()
        {
            if (!_sequence.TryGetNext(out var newEncounter))
            {
                BeginBossRushCompletion(_sequence.Previous().TransitionDelay);
                return;
            }

            PopLogger.Log("calling NextBoss.");

            if (!_sequence.IsFirstInSequence)
            {
                _currentEncounterComponent?.OnPlayerExit();
                _sequence.AfterEncounter?.Invoke();
            }
            _sequence.BeforeEncounter?.Invoke();
            // Before encounter
            newEncounter.SetupBeforeEnter?.Invoke();

            PopLogger.Log($"Starting next boss scene: {newEncounter.Scene} at {newEncounter.Marker}");
            var sceneInfo = new GameManager.SceneLoadInfo
            {
                SceneName = newEncounter.Scene,
                EntryGateName = newEncounter.Marker,
                PreventCameraFadeOut = true,
                AlwaysUnloadUnusedAssets = true
            };
            StartTransitionWithCallback(sceneInfo, _sequence.IsFirstInSequence ? 0.0f : _sequence.Previous().TransitionDelay, OnNewEncounterLoad, predicate: () =>
            {
                return CurrentEncounter.Scene == SceneManager.GetActiveScene().name;
            });
        }

        void TransitionFromBench()
        {
            if (!_sequence.TryGetNext(out var newEncounter))
            {
                BeginBossRushCompletion(_sequence.Previous().TransitionDelay);
                return;
            }

            if (!_sequence.IsFirstInSequence)
            {
                _currentEncounterComponent?.OnPlayerExit();
            }
            newEncounter.SetupBeforeEnter?.Invoke();
            var sceneInfo = new GameManager.SceneLoadInfo
            {
                SceneName = newEncounter.Scene,
                EntryGateName = newEncounter.Marker,
                PreventCameraFadeOut = true,
                AlwaysUnloadUnusedAssets = true
            };
            StartTransitionWithCallback(sceneInfo, doTransition: false, callback: OnNewEncounterLoad);
        }
        void PatchBadStates()
        {
            GameManager.instance.SetTimeScale(1.0f);
            GameCameras.instance.hudCamera.transform.Find("In-game/Anchor TL/Hud Canvas Offset/Hud Canvas").gameObject.LocateMyFSM("Slide Out").SendEvent("IN");
            EventRegister.SendEvent("SHOW HP");
        }

        void OnNewEncounterLoad()
        {
            PopLogger.Log("Encounter loaded...");
            if (!_sequence.IsFirstInSequence)
            {
                _sequence.Previous().TeardownAfterExit?.Invoke();
            }

            // patch timescale
            PatchBadStates();
            GameObject root_go = Instantiate(new GameObject("EncounterRoot"));

            // Instantiate the component using ComponentType from Definition
            _currentEncounterComponent = (EncounterBase)root_go.AddComponent(CurrentEncounter.ComponentType);

            _currentEncounterComponent.OnPlayerEnter();
            // Set up completion handling from the component
            var notification = _currentEncounterComponent.SetupCompletionNotification();

            // Special handling for bench transitions
            if (notification is BenchTransitionNotification bench_notif)
            {
                if (_sequence.TryPeekNext(out var nextEncounter))
                {
                    bench_notif.nextScene = nextEncounter.Scene;
                    bench_notif.nextGate = nextEncounter.Marker;
                    _currentEncounterComponent.EncounterCompleted += (_) =>
                    {
                        PopLogger.Log("Transitioning from bench....");
                        TransitionFromBench();
                    };
                }
                CoroutineUtil.WaitAndExecute(0.1f, () =>
                {
                    FadeSceneInHook.ForceCall();
                });
                return;
            }
            _currentEncounterComponent.EncounterCompleted += (_) =>
            {
                PopLogger.Log("Encounter completed, moving to next...");
                NextBoss();
            };


            CoroutineUtil.WaitAndExecute(0.3f, () =>
            {
                FadeSceneInHook.ForceCall();
            });
        }

        void StartTransitionWithCallback(GameManager.SceneLoadInfo info, float delay = 0.0f, Action callback = null, bool doTransition = true, Func<bool> predicate = null)
        {
            void Wrapper()
            {
                if (predicate is not null && !predicate())
                {
                    PopLogger.Log("did not satisfy condition....");
                    return;
                }
                GameManager.instance.OnFinishedEnteringScene -= Wrapper;
                callback?.Invoke();
                HeroController.instance.acceptingInput = true;
            }
            if (doTransition)
            {
                StartCoroutine(DoTransition(info, delay));
            }
            GameManager.instance.OnFinishedEnteringScene += Wrapper;
        }
        void StartTransitionWithCoroutine(GameManager.SceneLoadInfo info, float delay = 0.0f, IEnumerator callback = null, Action beforeTransition = null)
        {
            void Wrapper()
            {
                GameManager.instance.OnFinishedEnteringScene -= Wrapper;
                if (callback is not null)
                {
                    GameManager.instance.StartCoroutine(callback);
                }
                HeroController.instance.acceptingInput = true;
            }
            StartCoroutine(DoTransition(info, delay, beforeTransition));
            GameManager.instance.OnFinishedEnteringScene += Wrapper;
        }
        IEnumerator DoTransition(GameManager.SceneLoadInfo info, float delay = 0.0f, Action beforeTransition = null)
        {
            yield return new WaitForSeconds(delay);
            ScreenFaderUtils.Fade(ScreenFaderUtils.GetColour(), Color.black, 1.5f);
            yield return new WaitForSeconds(1.5f);
            HeroController.instance.acceptingInput = false;
            PopLogger.Log("fade is black");
            beforeTransition?.Invoke();
            yield return new WaitUntil(() => !GameManager.instance.IsInSceneTransition && !GameManager.instance.IsLoadingSceneTransition
            && !HeroController.instance.cState.hazardRespawning && !HeroController.instance.cState.hazardDeath);

            if (!HeroController.instance.cState.dead && !HeroController.instance.cState.transitioning)
            {
                GameManager.instance.BeginSceneTransition(info);
            }
        }

        void OnDestroy()
        {
            Instance = null;
        }

        public void Reset(bool patch = true)
        {
            _sequence = null;
            _isActive = false;
            FadeSceneInHook.Unload();
            if (patch)
            {
                HeroController.instance.OnDeath -= OnHornetDeath;
                GameManager.instance.OnFinishedEnteringScene -= OnNewEncounterLoad;
            }
        }
    }
}