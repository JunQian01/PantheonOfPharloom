using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using HutongGames.PlayMaker.Actions;
using JetBrains.Annotations;
using MonoMod.RuntimeDetour;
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
        static readonly bool DO_TELEPORT = true;

        private List<Encounter> _encounters;

        private int _encounterIndex = -1;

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

            CacheUtils.CachePlayerDataBools(bool_names);
            foreach (var name in bool_names)
            {
                _playerDataBools[name] = PlayerData.instance.GetBool(name);
                PlayerData.instance.SetBool(name, name.StartsWith("encountered", StringComparison.InvariantCulture));
            }
        }

        static void RestorePlayerData()
        {
            if (PlayerData.instance is null) return;
            CacheUtils.Restore();
        }
        void RestoreSpawnScene()
        {
            PlayerData.instance.respawnScene = _userState.Scene;
            PlayerData.instance.respawnMarkerName = _userState.Marker;
            PlayerData.instance.tempRespawnScene = "";
            PlayerData.instance.tempRespawnMarker = "";
            PopLogger.Log($"restoring scene and stuff: {PlayerData.instance.tempRespawnScene}, {PlayerData.instance.tempRespawnMarker}");
        }

        void AfterDeathOrCompletion()
        {
            // we always do these on death or completion
            Reset();
            _userState.Items.Apply(HeroController.instance);
        }
        void OnHornetDeath()
        {
            if (_userState is not null)
            {
                RestoreSpawnScene();
            }
            _encounters[_encounterIndex].OnExit?.Invoke();
            GameManager.instance.OnFinishedEnteringScene -= OnNewEncounterLoad;

            void Once()
            {
                PopLogger.Log("called once...");
                AfterDeathOrCompletion();
                
                //restore cocoon
                if (!string.IsNullOrEmpty(PlayerData.instance.HeroCorpseScene))
                {
                    HeroController.instance.CocoonBroken();
                    EventRegister.SendEvent(EventRegisterEvents.BreakHeroCorpse, null);
                }
                GameManager.instance.OnFinishedEnteringScene -= Once;
            }
            GameManager.instance.OnFinishedEnteringScene += Once;
        }
        public static void SetupNewSequence(List<Encounter> encounters, bool transition, bool recordState = true)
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
            Instance._encounters = encounters;
            Instance._isActive = true;
            PatchPlayerData();
            FadeSceneInHook.Init();
            FadeSceneInHook.SetEnabled(true);

            if (transition)
            {
                Instance.NextBoss();
            }
        }

        void BeginBossRushCompletion(float delay, IEnumerator finishCallback)
        {
            PopLogger.Log("Completed boss rush!");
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
            }, delay, finishCallback, () =>
            {
                GameManager.instance.RespawningHero = true;
            });
        }
        void NextBoss()
        {
            if (_encounterIndex >= 0)
            {
                CurrentEncounter.OnExit?.Invoke();
            }
            _encounterIndex++;

            PopLogger.Log("calling NextBoss.");
            if (_encounterIndex == _encounters.Count)
            {
                IEnumerator SceneAfterFinish()
                {
                    _encounters[_encounterIndex - 1].AfterExit?.Invoke();
                    AfterDeathOrCompletion();
                    yield return null;
                    //yield return new WaitForSeconds(1f);
                    //Fireworks.CreateFirework(HeroController.instance.gameObject.transform.position, 5f, Color.red);
                    PopLogger.Log("created fireworks");
                }
                PopLogger.Log("end reached");
                BeginBossRushCompletion(_encounters[_encounterIndex - 1].TransitionDelay, SceneAfterFinish());
                return;
            }
            var encounter = _encounters[_encounterIndex];
            // Before encounter
            encounter.BeforeEnter?.Invoke();

            PopLogger.Log($"Starting next boss scene: {encounter.SceneInfo}");
            StartTransitionWithCallback(encounter.SceneInfo, _encounterIndex == 0 ? 0.0f : _encounters[_encounterIndex - 1].TransitionDelay, OnNewEncounterLoad, predicate: () => { return CurrentEncounter.SceneInfo.SceneName == SceneManager.GetActiveScene().name; });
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
            EventRegister.SendEvent("SHOW HP");
        }

        void TeleportPlayerToCustomSpawn(Vector3 position)
        {
            HeroController.instance.transform.SetPosition2D(position);
            var pos = HeroController.instance.transform.position;
            GameManager.instance.cameraCtrl.SnapTo(pos.x, pos.y);
        }
        void OnNewEncounterLoad()
        {
            PopLogger.Log("Encounter loaded...");
            if (_encounterIndex > 0)
            {
                _encounters[_encounterIndex - 1].AfterExit?.Invoke();
            }
            CurrentEncounter.AfterEnter?.Invoke();

            // patch timescale
            PatchBadStates();
            GameObject root_go = Instantiate(new GameObject("BossRushController"));
            IEncounterCompletedNotification notification = EncounterCompletionRegistry.AddEncounterCompletion(root_go, CurrentEncounter);

            static IEnumerator WaitThenFade(float delay)
            {
                yield return new WaitForSeconds(delay);
                FadeSceneInHook.ForceCall();
            }


            if (notification is BenchTransitionNotification bench_notif)
            {
                bench_notif.nextScene = NextEncounter.SceneInfo.SceneName;
                bench_notif.nextGate = NextEncounter.SceneInfo.EntryGateName;
                notification.OnEncounterCompleted += () =>
                {
                    PopLogger.Log("Transitioning from bench....");
                    TransitionFromBench();
                };
                GameManager.instance.StartCoroutine(WaitThenFade(0.1f));
            }
            else
            {
                var bosses = BossEncounterCompleteNotification.GetHealthManagers(CurrentEncounter.BossPathFromRoot).ToArray();
                //UIManager.instance.BlankScreen(true);
                /*
                    TODO: This can be changed to just creating a object with TransitionPoint and then changing to
                    using OnBeforeFinishedTransition hook then specify the custom entry point name.
                    OnBeforeFinishedTransition gets called before EnterHero which is where the transition gate is found.
                */
                if (DO_TELEPORT && !CurrentEncounter.SkipTeleport)
                {
                    if (CurrentEncounter.CustomSpawnPoint.HasValue)
                    {
                        TeleportPlayerToCustomSpawn(CurrentEncounter.CustomSpawnPoint.Value);
                    }
                    else
                    {
                        if (bosses.Length > 0)
                        {
                            var grond = HeroController.instance.FindGroundPoint(bosses[0].transform.position, true);
                            TeleportPlayerToCustomSpawn(grond);
                        }
                        else
                        {
                            PopLogger.LogError("Could not find boss to teleport to, set custom spawn point");
                        }
                    }
                }
                else
                {
                    PopLogger.Log("skipping teleport");
                }

                // apply scaling
                foreach (var boss in bosses)
                {
                    CurrentEncounter.ScaleHealth?.Invoke(boss);
                    PopLogger.LogWarning($"Scaled HP for {boss}");
                }

                if (TransitionPoint.TransitionPoints is not null)
                {
                    foreach (var point in TransitionPoint.TransitionPoints)
                    {
                        if (point is null) continue;
                        // To prevent lace's weird platform from being activated
                        if (point.name.Contains("door")) continue;
                        point.activated = false;
                        if (point.collider is not null)
                        {
                            point.collider.isTrigger = false;
                        }
                        PopLogger.Log($"patched transition: {point}");
                    }
                }
                var points = TransitionPoint.TransitionPoints ?? [];
                notification.OnEncounterCompleted += () =>
                {
                    PopLogger.Log("calling current encounte exit....");
                    NextBoss();
                };
                GameManager.instance.StartCoroutine(WaitThenFade(0.3f));
            }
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
            yield return new WaitUntil(() => !GameManager.instance.IsInSceneTransition && !GameManager.instance.IsLoadingSceneTransition);
            HeroController.instance.acceptingInput = false;
            beforeTransition?.Invoke();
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
            FadeSceneInHook.Unload();
            if (patch)
            {
                RestorePlayerData();
                HeroController.instance.OnDeath -= OnHornetDeath;
                GameManager.instance.OnFinishedEnteringScene -= OnNewEncounterLoad;
            }
        }
    }
}