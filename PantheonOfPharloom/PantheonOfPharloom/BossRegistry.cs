using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GenericVariableExtension;
using HutongGames.PlayMaker.Actions;
using TMProOld;
using UnityEngine;


namespace PantheonOfPharloom
{
    public struct Encounter
    {
        public Encounter()
        {

        }
        public string Name { get; init; }
        public GameManager.SceneLoadInfo SceneInfo { get; init; }
        public Action BeforeEnter { get; init; }

        public Action AfterEnter { get; init; }
        public Action OnExit { get; init; }

        public Action AfterExit { get; init; }

        public bool IsSafe { get; init; }

        public string[] BossPathFromRoot { get; init; } = new string[0];

        public bool SpecialDeath { get; init; } = false;

        // this should ptolly be its own thing instead of being here....
        public float TransitionDelay { get; init; } = 5.0f;

        public Vector2? CustomSpawnPoint { get; init; }

        public bool SkipTeleport { get; init; } = false;

        public Action<HealthManager> ScaleHealth { get; init; }
    }

    public struct BossInfo
    {
        public string Name { get; init; }
        public string JournalRecordName { get; init; }
        public List<Encounter> Encounters { get; init; }
    }

    public static class BossRegistry
    {

        // todo move this elsewhere

        enum NailType
        {
            Old,
            Sharpened,
            Shining,
            Hivesteel,
            Palesteel
        };

        static float GetNailDamage(NailType type)
        {
            return type switch
            {
                NailType.Old => 5f,
                NailType.Sharpened => 9f,
                NailType.Shining => 13f,
                NailType.Hivesteel => 17f,
                NailType.Palesteel => 21f,
                _ => throw new NotImplementedException()
            };
        }

        static float GetMultiplier(NailType type)
        {
            var ratio = GetNailDamage(NailType.Palesteel) / GetNailDamage(type);
            return Mathf.Max(1f, ratio);
        }
        static void ScaleToNail(HealthManager hm, NailType type)
        {
            hm.hp = Mathf.CeilToInt(GetMultiplier(type) * hm.hp);
            hm.initHp = hm.hp;
            hm.AddHP(hm.hp, hm.hp);
            PopLogger.Log($"Scaled health for {hm.gameObject} to {hm.hp}");
        }

        static void ScaleTransitionHP(string boss_path, string fsm_name, NailType type, params string[] variables)
        {
            var boss = GameObject.Find(boss_path) ?? GameObjectUtil.FindGameObjectFromScene(boss_path);
            if (boss is null)
            {
                PopLogger.Log("Could not find boss to scale HP");
                return;
            }

            var fsm = boss.LocateMyFSM(fsm_name);

            if (fsm is null)
            {
                PopLogger.Log("could not find fsm for scaling");
                return;
            }

            foreach (var var_name in variables)
            {
                var fsm_int = fsm.FsmVariables.GetFsmInt(var_name);
                if (fsm_int is null)
                {
                    PopLogger.Log($"Could not find fsm int: {var_name}");
                    continue;
                }
                fsm_int.Value = Mathf.CeilToInt(fsm_int.Value * GetMultiplier(type));
                PopLogger.Log($"Setting {var_name} to {fsm_int.Value}");
            }

            PopLogger.Log($"Patched transition hps for {boss}");
        }

        static Action<HealthManager> ScaleToOldNail = (hm) => ScaleToNail(hm, NailType.Old);
        static Action<HealthManager> ScaleToSharpenedNail = (hm) => ScaleToNail(hm, NailType.Sharpened);
        static Action<HealthManager> ScaleToShiningNail = (hm) => ScaleToNail(hm, NailType.Shining);
        static Action<HealthManager> ScaleToHivesteelNail = (hm) => ScaleToNail(hm, NailType.Hivesteel);
        public static List<BossInfo> BossInfos = new()
        {
            new BossInfo
            {
                Name = "Mossbone Mother",
                JournalRecordName = "Mossbone Mother",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Moss Mother",
                        SceneInfo = new GameManager.SceneLoadInfo {
                            SceneName = "Tut_03",
                            EntryGateName = "right1",
                            Visualization = GameManager.SceneLoadVisualizations.ThreadMemory,
                            PreventCameraFadeOut = false,
                        },
                        BeforeEnter = () => {
                            PlayerData.instance.defeatedMossMother = false;
                            PlayerData.instance.encounteredMossMother = false;
                        },
                        AfterEnter = () =>
                        {
                            GameObjectUtil.FindGameObjectFromScene("Black Thread States/Normal World/Battle Scene/Wave 1")?.gameObject?.SetActive(true);
                        },
                        OnExit = () => {
                            PlayerData.instance.encounteredMossMother = true;
                            PlayerData.instance.defeatedMossMother = true;
                        },
                        BossPathFromRoot = new [] { "Black Thread States/Normal World/Battle Scene/Wave 1/Mossbone Mother" },
                        ScaleHealth = ScaleToOldNail
                    },
                    new Encounter
                    {
                        Name = "Moss Mother 2",
                        SceneInfo = new GameManager.SceneLoadInfo {
                            SceneName = "Weave_03",
                            EntryGateName = "right1",
                        },
                        BeforeEnter = () =>
                        {

                            if (SceneData.instance.persistentBools.scenes.TryGetValue("Weave_03", out var scene_data))
                            {
                                if (scene_data.TryGetValue("Boss Scene", out var defeatedMothers))
                                {
                                    defeatedMothers.Value = false;
                                }
                            }
                        },
                        AfterEnter = () =>
                        {
                            ScaleTransitionHP("Mossbone Mother A", "Control", NailType.Sharpened, "HP P2", "HP Call Buddy", "HP Half");
                        },
                        CustomSpawnPoint = new Vector2(15f, 21f),
                        ScaleHealth = ScaleToSharpenedNail
                    },
                }
            },
            new BossInfo
            {
                Name = "Skull King",
                JournalRecordName = "Skull King",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Skull Tyrant",
                        SceneInfo = new GameManager.SceneLoadInfo {
                            SceneName = "Bone_15",
                            EntryGateName = "left1"
                        },
                        BeforeEnter = () => { },
                        OnExit = () => { },
                        BossPathFromRoot = new [] { "Boss Scene/Skull King" },
                        ScaleHealth = ScaleToShiningNail
                    }
                }
            },
            new BossInfo
            {
                Name = "Bone Flyer Giant",
                JournalRecordName = "Bone Flyer Giant",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Savage Beastfly",
                        SceneInfo = new GameManager.SceneLoadInfo {
                            SceneName = "Ant_19",
                            EntryGateName = "left1",
                            Visualization = GameManager.SceneLoadVisualizations.Default,
                            PreventCameraFadeOut = false
                        },
                        BeforeEnter = () => {
                            PlayerData.instance.defeatedBoneFlyerGiant = false;
                        },
                        OnExit = () => {
                            PlayerData.instance.defeatedBoneFlyerGiant = true;
                        },
                        BossPathFromRoot = new [] { "Boss Control/Boss Scene/Bone Flyer Giant" },
                        CustomSpawnPoint = new Vector2(63f, 34.6f),
                        ScaleHealth = ScaleToHivesteelNail
                    },
                    new Encounter
                    {
                        Name = "Savage Beastfly 2",
                        SceneInfo = new GameManager.SceneLoadInfo {
                            SceneName = "Bone_East_08",
                            EntryGateName = "right1",
                        },
                        BeforeEnter = () => {
                            PlayerData.instance.QuestCompletionData.SetData("Beastfly Hunt", QuestCompletionData.Accepted);
                            CacheUtils.CachePlayerDataBools(
                            nameof(PlayerData.instance.defeatedBoneFlyerGiantGolemScene),
                            nameof(PlayerData.instance.defeatedSongGolem)
                            );
                            PlayerData.instance.defeatedBoneFlyerGiantGolemScene = false;
                            PlayerData.instance.defeatedSongGolem = true;
                        },
                        OnExit = () =>
                        {
                            CacheUtils.Restore();
                        },
                        BossPathFromRoot = new [] { "Boss Scene Beastfly/Beastfly States/Active/Bone Flyer Giant" },
                        CustomSpawnPoint = new Vector2(82f, 8f),
                        ScaleHealth = ScaleToHivesteelNail
                    },
                    new Encounter
                    {
                        Name = "Savage Beastfly (Void)",
                        SceneInfo = new GameManager.SceneLoadInfo {
                            SceneName = "Ant_19",
                            EntryGateName = "left1",
                            Visualization = GameManager.SceneLoadVisualizations.Default,
                            PreventCameraFadeOut = false
                        },
                        BeforeEnter = () => {
                            CacheUtils.CachePlayerDataBools(nameof(PlayerData.instance.blackThreadWorld));
                            PlayerData.instance.defeatedBoneFlyerGiant = false;
                            PlayerData.instance.blackThreadWorld = true;
                        },
                        OnExit = () => {
                            CacheUtils.Restore();
                            PlayerData.instance.defeatedBoneFlyerGiant = true;
                        },
                        BossPathFromRoot = new [] { "Boss Control/Boss Scene/Bone Flyer Giant" },
                        CustomSpawnPoint = new Vector2(63f, 34.6f),
                        // no sacling
                    },
                    new Encounter
                    {
                        Name = "Savage Beastfly 2 (Void)",
                        SceneInfo = new GameManager.SceneLoadInfo {
                            SceneName = "Bone_East_08",
                            EntryGateName = "right1",
                        },
                        BeforeEnter = () => {
                            PlayerData.instance.QuestCompletionData.SetData("Beastfly Hunt", QuestCompletionData.Accepted);
                            CacheUtils.CachePlayerDataBools(
                            nameof(PlayerData.instance.defeatedBoneFlyerGiantGolemScene),
                            nameof(PlayerData.instance.defeatedSongGolem),
                            nameof(PlayerData.instance.blackThreadWorld)
                            );
                            PlayerData.instance.defeatedBoneFlyerGiantGolemScene = false;
                            PlayerData.instance.defeatedSongGolem = true;
                            PlayerData.instance.blackThreadWorld = true;
                        },
                        OnExit = () =>
                        {
                            CacheUtils.Restore();
                        },
                        BossPathFromRoot = new [] { "Boss Scene Beastfly/Beastfly States/Active/Bone Flyer Giant" },
                        CustomSpawnPoint = new Vector2(82f, 8f),
                        ScaleHealth = ScaleToShiningNail
                    }
                }
            },
            new BossInfo
            {
                Name = "Bone Beast",
                JournalRecordName = "Bone Beast",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Bell Beast",
                        SceneInfo = new GameManager.SceneLoadInfo {

                            SceneName = "Bone_05",
                            EntryGateName = "left1",
                            Visualization = GameManager.SceneLoadVisualizations.ThreadMemory,
                            PreventCameraFadeOut = false,
                        },
                        AfterEnter = () =>
                        {
                            ScaleTransitionHP("Boss Scene/Bone Beast", "Control", NailType.Sharpened, "P2 HP");
                        },
                        BeforeEnter = () => {
                            PlayerData.instance.defeatedBellBeast = false;
                            PlayerData.instance.encounteredBellBeast = true;
                        },
                        OnExit = () => {
                            PlayerData.instance.defeatedBellBeast = true;
                        },
                        BossPathFromRoot = new [] { "Boss Scene/Bone Beast" },
                        CustomSpawnPoint = new Vector2(83f, 4f),
                        ScaleHealth = ScaleToSharpenedNail
                    }
                }
            },
            new BossInfo
            {
                Name = "Dock Guard Thrower",
                JournalRecordName = "Dock Guard Thrower",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Signis & Gron",
                        SceneInfo = new GameManager.SceneLoadInfo
                        {
                            SceneName = "Dock_09",
                            EntryGateName = "right1"
                        },
                        BeforeEnter = () => { },
                        AfterEnter = () =>
                        {
                            var boss = GameObjectUtil.FindGameObjectFromScene("Boss Scene/Dock Guard Slasher");
                            if (boss is not null)
                            {
                                ScaleTransitionHP("Boss Scene/Dock Guard Slasher", "Control",
                                NailType.Hivesteel,
                                "P2 HP",
                                "P3 HP",
                                "P4 HP"
                                );
                            }
                        },
                        OnExit = () => { },
                        BossPathFromRoot = new string[] { "Boss Scene/Dock Guard Slasher", "Boss Scene/Dock Guard Thrower"},
                        SpecialDeath = true, CustomSpawnPoint = new Vector2(40f, 8f),
                        ScaleHealth = ScaleToHivesteelNail
                    }
                }
            },
            new BossInfo
            {
                Name = "Song Golem",
                JournalRecordName = "Song Golem",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Fourth Chorus",
                        SceneInfo = new GameManager.SceneLoadInfo {
                            SceneName = "Bone_East_08",
                            EntryGateName = "right1"
                        },
                        BeforeEnter = () => { },
                        OnExit = () => { },
                        BossPathFromRoot = new [] { "Boss Scene/song_golem/Song_Butt/SG_waist/Torso/SG_head" },
                        SpecialDeath = true,
                    }
                }
            },
            new BossInfo
            {
                Name = "Bone Hunter Trapper",
                JournalRecordName = "Bone Hunter Trapper",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Gurr",
                        SceneInfo = new GameManager.SceneLoadInfo
                        {
                            SceneName = "Bone_East_18b",
                            EntryGateName = "top1"
                        },
                        BeforeEnter = () => { PlayerData.instance.encounteredAntTrapper = true; },
                        OnExit = () => { }
                    }
                }
            },
            new BossInfo
            {
                Name = "Hunter Queen",
                JournalRecordName = "Hunter Queen",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Kramelita",
                        SceneInfo = new GameManager.SceneLoadInfo {
                            SceneName = "Memory_Ant_Queen",
                            EntryGateName = "door_wakeInMemory",
                            Visualization = GameManager.SceneLoadVisualizations.ThreadMemory,
                            PreventCameraFadeOut = false
                        },
                        BeforeEnter = () => { PlayerData.instance.defeatedAntQueen = false; },
                        AfterEnter = () =>
                        {
                            if (PantheonOfPharloom.Instance.IgnoreGauntlets.Value)
                            {

                                var battle_scene = GameObject.Find("Boss Scene/Battle Scene")?.gameObject?.GetComponent<BattleScene>();

                                if (battle_scene is null) return;
                                IEnumerator WaitForChallenge()
                                {
                                    yield return new WaitUntil(() => battle_scene.started);
                                    battle_scene.BattleCompleted();
                                    battle_scene.DoEndBattle();
                                }
                                GameManager.instance.StartCoroutine(WaitForChallenge());
                            }
                        },
                        OnExit = () => { PlayerData.instance.defeatedAntQueen = true; },
                    }
                }
            },
            new BossInfo
            {
                Name = "Vampire Gnat",
                JournalRecordName = "Vampire Gnat",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Moorwing",
                        SceneInfo = new GameManager.SceneLoadInfo {
                            SceneName = "Greymoor_08",
                            EntryGateName = "top1",
                            Visualization = GameManager.SceneLoadVisualizations.Default,
                            PreventCameraFadeOut = true
                        },
                        BeforeEnter = () => { PlayerData.instance.defeatedVampireGnatBoss = false; },
                        AfterEnter = () =>
                        {
                            ScaleTransitionHP("Vampire Gnat Scene/Vampire Gnat", "Control", NailType.Sharpened, "P2 HP");
                        },
                        OnExit = () => { PlayerData.instance.defeatedVampireGnatBoss = true; },
                        BossPathFromRoot = new [] { "Vampire Gnat Scene/Vampire Gnat" },
                        ScaleHealth = ScaleToSharpenedNail
                    }
                }
            },
            new BossInfo
            {
                Name = "Wisp Pyre Effigy",
                JournalRecordName = "Wisp Pyre Effigy",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Father of Flame",
                        SceneInfo = new GameManager.SceneLoadInfo
                        {
                            SceneName = "Belltown_08",
                            EntryGateName = "right1"
                        },
                        BeforeEnter = () => { },
                        OnExit = () => { },
                        TransitionDelay = 0.0f, CustomSpawnPoint = new Vector2(67f, 12f)
                    }
                }
            },
            new BossInfo
            {
                Name = "Crawfather",
                JournalRecordName = "Crawfather",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Crawfather",
                        SceneInfo = new GameManager.SceneLoadInfo
                        {
                            SceneName = "Room_CrowCourt_02",
                            EntryGateName = "top1"
                        },
                        BeforeEnter = () =>
                        {
                            PlayerData.instance.encounteredCrowCourt = true;
                        },
                        OnExit = () => { }
                    }
                }
            },
            new BossInfo
            {
                Name = "Roachkeeper Chef",
                JournalRecordName = "Roachkeeper Chef",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Chef Lugoli",
                        SceneInfo = new GameManager.SceneLoadInfo
                        {
                            SceneName = "Dust_Chef",
                            EntryGateName = "left1"
                        },
                        BeforeEnter = () => { },
                        OnExit = () => { },
                        ScaleHealth = ScaleToShiningNail
                    }
                }
            },
            new BossInfo
            {
                Name = "Swamp Shaman",
                JournalRecordName = "Swamp Shaman",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Groal",
                        SceneInfo = new GameManager.SceneLoadInfo
                        {
                            SceneName = "Shadow_18",
                            EntryGateName = "right1"
                        },
                        BeforeEnter = () => { },
                        OnExit = () => { },
                        SpecialDeath = true, CustomSpawnPoint = new Vector2(55f, 12f)
                    }
                }
            },
            new BossInfo
            {
                Name = "Splinter Queen",
                JournalRecordName = "Splinter Queen",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Sister Splinter",
                        SceneInfo = new GameManager.SceneLoadInfo {
                            SceneName = "Shellwood_18",
                            EntryGateName = "right1"
                        },
                        BeforeEnter = () => { },
                        AfterEnter = () =>
                        {
                            ScaleTransitionHP("Boss Scene Parent/Boss Scene/Splinter Queen", "Control", NailType.Sharpened,
                            "HP",
                            "P2 HP",
                            "P3 HP"
                            );
                        },
                        OnExit = () => { },
                        BossPathFromRoot = new [] { "Boss Scene Parent/Boss Scene/Splinter Queen" },
                        ScaleHealth = ScaleToSharpenedNail
                    }
                }
            },
            new BossInfo
            {
                Name = "Seth",
                JournalRecordName = "Seth",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Seth",
                        SceneInfo = new GameManager.SceneLoadInfo
                        {
                            SceneName = "Shellwood_22",
                            EntryGateName = "right1"
                        },
                        BeforeEnter = () => { },
                        OnExit = () => { },
                        CustomSpawnPoint = new Vector2(121f, 7f),
                    }
                }
            },
            new BossInfo
            {
                Name = "Flower Queen",
                JournalRecordName = "Flower Queen",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Nyleth",
                        SceneInfo = new GameManager.SceneLoadInfo
                        {
                            SceneName = "Shellwood_11b_Memory",
                            EntryGateName = "door_wakeInMemory"
                        },
                        BeforeEnter = () => { },
                        OnExit = () => { }, CustomSpawnPoint = new Vector2(18f, 110f)
                    }
                }
            },
            new BossInfo
            {
                Name = "Last Judge",
                JournalRecordName = "Last Judge",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Last Judge",
                        SceneInfo = new GameManager.SceneLoadInfo {
                            SceneName = "Coral_Judge_Arena",
                            EntryGateName = "left1"
                        },
                        AfterEnter = () =>
                        {
                            ScaleTransitionHP("Boss Scene/Last Judge", "Control", NailType.Shining, "HP", "HP P2", "HP P3");
                        },
                        BeforeEnter = () => {
                            GameManager.instance.playerData.bellShrineBellhart = true;
                            GameManager.instance.playerData.bellShrineEnclave = true;
                            GameManager.instance.playerData.bellShrineGreymoor = true;
                            GameManager.instance.playerData.bellShrineShellwood = true;
                            GameManager.instance.playerData.bellShrineWilds = true;
                            GameManager.instance.playerData.bellShrineBoneForest = true;
                            GameManager.instance.playerData.encounteredLastJudge = true;
                            GameManager.instance.playerData.defeatedLastJudge = false;

                            if (SceneData.instance.persistentBools.scenes.TryGetValue("Coral_Judge_Arena", out var scene_data))
                            {
                                if (scene_data.TryGetValue("Last Judge", out var defeatedJudge))
                                {
                                    defeatedJudge.Value = false;
                                }
                            }
                         },
                        OnExit = () => { },
                        BossPathFromRoot = new [] { "Boss Scene/Last Judge" },
                        TransitionDelay = 0.0f, CustomSpawnPoint = new Vector2(25f, 25f),
                        ScaleHealth = ScaleToShiningNail
                    }
                }
            },
            new BossInfo
            {
                Name = "Coral Conch Driller Giant",
                JournalRecordName = "Coral Conch Driller Giant",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Double Conchfly",
                        SceneInfo = new GameManager.SceneLoadInfo {
                      SceneName = "Coral_11",
                      EntryGateName = "left1"
                        },
                        BeforeEnter = () => { },
                        OnExit = () => { },
                        TransitionDelay = 0.0f, CustomSpawnPoint = new Vector2(60f, 15f),
                        ScaleHealth = ScaleToShiningNail
                    },
                    new Encounter
                    {
                        Name = "Single Conchfly",
                        SceneInfo = new GameManager.SceneLoadInfo
                        {
                            SceneName = "Coral_27",
                            EntryGateName = "left1"
                        },
                        BeforeEnter = () => { },
                        OnExit = () => { },  CustomSpawnPoint = new Vector2(20f, 34f),
                    },
                }
            },
            new BossInfo
            {
                Name = "Coral Warrior Grey",
                JournalRecordName = "Coral Warrior Grey",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Watcher",
                        SceneInfo = new GameManager.SceneLoadInfo
                        {
                            SceneName = "Coral_39",
EntryGateName = "right1"
                        },
                        BeforeEnter = () => { },
                        OnExit = () => { }
                    }
                }
            },
            new BossInfo
            {
                Name = "Coral King",
                JournalRecordName = "Coral King",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Khann",
                        SceneInfo = new GameManager.SceneLoadInfo
                        {
                            SceneName = "Memory_Coral_Tower",
                            EntryGateName = "door_wakeInMemory"
                        },
                        BeforeEnter = () => { },
                        OnExit = () => { },
                        SpecialDeath = true,
                        CustomSpawnPoint = new Vector2(35f, 360f)
                    }
                }
            },
            new BossInfo
            {
                Name = "Song Knight",
                JournalRecordName = "Song Knight",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Second Sentinel",
                        SceneInfo = new GameManager.SceneLoadInfo
                        {
                            SceneName = "Hang_17b", EntryGateName = "left1"
                        },
                        BeforeEnter = () => { },
                        OnExit = () => { }, CustomSpawnPoint = new Vector2(32f, 5f),
                        ScaleHealth = ScaleToShiningNail
                    }
                }
            },
            new BossInfo
            {
                Name = "Conductor Boss",
                JournalRecordName = "Conductor Boss",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Unravelled",
                        SceneInfo = new GameManager.SceneLoadInfo { SceneName = "Ward_02", EntryGateName = "right1"},
                        BeforeEnter = () =>
                        {
                            GameManager.instance.playerData.collectedWardBossKey = true;
                        },
                        OnExit = () => { },
                        TransitionDelay = 0.0f
                    }
                }
            },
            new BossInfo
            {
                Name = "Clockwork Dancer",
                JournalRecordName = "Clockwork Dancer",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Cogwork Dancers",
                        SceneInfo = new GameManager.SceneLoadInfo { SceneName = "Cog_Dancers", EntryGateName = "left1"},
                        BeforeEnter = () => { },
                        AfterEnter = () =>
                        {
                            ScaleTransitionHP("Dancer Control", "Control", NailType.Sharpened,
                                "Phase 1 HP",
                                "Phase 2 HP",
                                "Phase 3 HP",
                                "Phase 4 HP"
                            );
                        },
                        OnExit = () => { },
                        TransitionDelay = 0.0f,
                        ScaleHealth = ScaleToSharpenedNail
                    }
                }
            },
            new BossInfo
            {
                Name = "Trobbio",
                JournalRecordName = "Trobbio",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Trobbio",
                        SceneInfo = new GameManager.SceneLoadInfo
                        {
                            SceneName = "Library_13",
                            EntryGateName = "left1"
                        },
                        AfterEnter = () =>
                        {
                            ScaleTransitionHP("Grand Stage Scene/Boss Scene Trobbio/Trobbio", "Control", NailType.Shining, "P2 HP");
                        },
                        BeforeEnter = () => { PlayerData.instance.encounteredTrobbio = true; },
                        OnExit = () => { },
                        BossPathFromRoot = new [] { "Grand Stage Scene/Boss Scene Trobbio/Trobbio" },
                        SpecialDeath = true,
                        ScaleHealth = ScaleToShiningNail
                    }
                }
            },
            new BossInfo
            {
                Name = "Tormented Trobbio",
                JournalRecordName = "Tormented Trobbio",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Tormented Trobbio",
                        SceneInfo = new GameManager.SceneLoadInfo
                        {
                            SceneName = "Library_13",
                            EntryGateName = "left1"
                        },
                        BeforeEnter = () => { PlayerData.instance.blackThreadWorld = true;
                            PlayerData.instance.encounteredTormentedTrobbio = true;
                        },
                        AfterEnter = () =>
                        {
                            GameObjectUtil.FindGameObjectFromScene("Grand Stage Scene/Boss Scene TormentedTrobbio")?.SetActive(true);
                        },
                        OnExit = () => { },
                        BossPathFromRoot = new [] { "Grand Stage Scene/Boss Scene TormentedTrobbio/Tormented Trobbio" },
                        CustomSpawnPoint = new Vector2(64f, 15f)
                    }
                }
            },
            new BossInfo
            {
                Name = "Slab Fly Broodmother",
                JournalRecordName = "Slab Fly Broodmother",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Broodmother",
                        SceneInfo = new GameManager.SceneLoadInfo { SceneName = "Slab_16b", EntryGateName = "left1"},
                        BeforeEnter = () => { },
                        OnExit = () => { }, CustomSpawnPoint = new Vector2(60f, 6f)
                    }
                }
            },
            new BossInfo
            {
                Name = "Cloverstag White",
                JournalRecordName = "Cloverstag White",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Palestag",
                        SceneInfo = new GameManager.SceneLoadInfo { SceneName = "Clover_19", EntryGateName = "left1"},
                        BeforeEnter = () =>
                        {
                        },
                        OnExit = () => { }
                    }
                }
            },
            new BossInfo
            {
                Name = "Clover Dancer",
                JournalRecordName = "Clover Dancer",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Clover Dancer",
                        SceneInfo = new GameManager.SceneLoadInfo { SceneName = "Clover_10", EntryGateName = "left1"},
                        BeforeEnter = () =>
                        {
                            if (SceneData.instance.persistentBools.scenes.TryGetValue("Clover_10", out var scene_data))
                            {
                                if (scene_data.TryGetValue("Dancer A", out var defeatedJudge))
                                {
                                    defeatedJudge.Value = false;
                                }
                            }
                        },
                        OnExit = () => { }, TransitionDelay = 0.0f, BossPathFromRoot = new [] { "Boss Scene/Dancer Control/Dancer A"},
                        CustomSpawnPoint = new Vector2(93f, 38f)
                    }
                }
            },
            new BossInfo
            {
                Name = "Giant Centipede",
                JournalRecordName = "Giant Centipede",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Bell Eater",
                        SceneInfo = new GameManager.SceneLoadInfo { SceneName = "Bellway_Centipede_Arena", EntryGateName = "top1"},
                        BeforeEnter = () => { },
                        OnExit = () => { },
                        BossPathFromRoot = new [] { "Boss Scene/Giant Centipede Butt", "Boss Scene/Giant Centipede Head"},
                        TransitionDelay = 0.0f
                    }
                }
            },
            new BossInfo
            {
                Name = "Pinstress Boss",
                JournalRecordName = "Pinstress Boss",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Pinstress",
                        SceneInfo = new GameManager.SceneLoadInfo { SceneName = "Peak_07", EntryGateName = "top2"},
                        BeforeEnter = () =>
                        {
                            PlayerData.instance.QuestCompletionData.SetData("Pinstress Battle", QuestCompletionData.Accepted);
                            CacheUtils.CachePlayerDataBools(nameof(PlayerData.instance.blackThreadWorld));
                            PlayerData.instance.blackThreadWorld = true;
                        },
                        AfterEnter = () =>
                        {
                            var npc_fsm = GameObjectUtil.FindGameObjectFromScene("Pinstress Control/Pinstress Scene/Pinstress Boss/NPC")?.LocateMyFSM("NPC Control");
                            var wake_3 = npc_fsm.GetState("Wake 3");
                            wake_3.Transitions = [];
                            wake_3.AddTransition("FINISHED", "Battle Start");
                        },
                        OnExit = () =>
                        {
                            PopLogger.Log("called on exit");
                            CacheUtils.Restore();
                        },
                        SpecialDeath = true,
                        TransitionDelay = 2f
                    }
                }
            },
            new BossInfo
            {
                Name = "Spinner Boss",
                JournalRecordName = "Spinner Boss",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Widow",
                        SceneInfo = new GameManager.SceneLoadInfo {
                            SceneName="Belltown_Shrine",
                            EntryGateName = "top1",
                        },
                        BeforeEnter = () =>
                        {
                            PlayerData.instance.encounteredSpinner = true;
                            PlayerData.instance.bellShrineBellhart = false;
                            if (SceneData.instance.persistentInts.scenes.TryGetValue("Belltown_Shrine", out var scene_data))
                            {
                                if (scene_data.TryGetValue("Bellshrine Sequence Bellhart", out var state))
                                {
                                    state.Value = 0;
                                }
                            }

                        },
                        AfterEnter = () =>
                        {
                            var boss_path ="Black Thread States Thread Only Variant/Normal World/Boss Scene/Spinner Boss";

                            ScaleTransitionHP(boss_path, "Control", NailType.Old, "P2 HP", "P3 HP");
                            ScaleTransitionHP(boss_path, "Fake Death", NailType.Old, "P3 HP");

                        },
                        AfterExit = () =>
                        {
                            GameManager.instance.StartCoroutine(HeroController.instance.Respawn(HeroController.instance.transform));
                        },
                        OnExit = () => { },
                        BossPathFromRoot = new [] { "Black Thread States Thread Only Variant/Normal World/Boss Scene/Spinner Boss" },
                        TransitionDelay = 0.0f, CustomSpawnPoint = new Vector2(49f, 28f),
                        ScaleHealth = ScaleToOldNail
                    }
                }
            },
            new BossInfo
            {
                Name = "First Weaver",
                JournalRecordName = "First Weaver",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "First Sinner",
                        SceneInfo = new GameManager.SceneLoadInfo { SceneName = "Slab_10b", EntryGateName = "left1"},
                        BeforeEnter = () =>
                        {
                        },
                        AfterEnter = () =>
                        {
                            ScaleTransitionHP("Boss Scene/First Weaver", "Control", NailType.Shining, "HP", "Can Bind HP", "P2 HP", "Max HP");
                        },
                        OnExit = () => { }, CustomSpawnPoint = new Vector2(38f, 10f),
                        TransitionDelay = 0.0f,
                        ScaleHealth = ScaleToShiningNail
                    }
                }
            },
            new BossInfo
            {
                Name = "Phantom",
                JournalRecordName = "Phantom",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Phantom",
                        SceneInfo = new GameManager.SceneLoadInfo
                        {
                            SceneName = "Organ_01",
                            EntryGateName = "left1"
                        },
                        BeforeEnter = () => { PlayerData.instance.encounteredPhantom = true; },
                        OnExit = () =>
                        {
PopLogger.Log("repatched time scale");
                            // need this to fix slow
                        },
                        AfterExit = () =>
                        {
                            GameManager.instance.StartCoroutine(HeroController.instance.Respawn(HeroController.instance.transform));
                        },
                        BossPathFromRoot = new [] { "Boss Scene/Phantom" },
                        TransitionDelay = 0.0f,
                        ScaleHealth = ScaleToShiningNail
                    }
                }
            },
            new BossInfo
            {
                Name = "Lace",
                JournalRecordName = "Lace",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Fire Lace",
                        SceneInfo = new GameManager.SceneLoadInfo {
                            SceneName = "Bone_East_12",
                            EntryGateName = "bot1",
                            Visualization = GameManager.SceneLoadVisualizations.ThreadMemory,
                            PreventCameraFadeOut = false
                        },
                        BeforeEnter = () => {
                            PlayerData.instance.defeatedLace1 = false;
                            PlayerData.instance.encounteredLace1 = true;
                            PlayerData.instance.encounteredLace1Grotto = false;
                            PlayerData.instance.encounteredLaceBlastedBridge = false;
                        },
                        AfterEnter = () =>
                        {
                            ScaleTransitionHP("Boss Scene/Lace Boss1", "Control", NailType.Old, "Rage HP");
                        },
                        OnExit = () => {
                            PlayerData.instance.defeatedLace1 = true;
                        },
                        BossPathFromRoot = new [] { "Boss Scene/Lace Boss1" },
                        CustomSpawnPoint = new Vector2(86f, 8f),
                        ScaleHealth = ScaleToOldNail
                    },
                    new Encounter
                    {
                        Name = "Flower Lace",
                        SceneInfo = new GameManager.SceneLoadInfo { SceneName = "Song_Tower_01", EntryGateName = "door_cutsceneEndLaceTower"},
                        AfterEnter = () =>
                        {
                            ScaleTransitionHP("Boss Scene/Lace Boss2 New", "Control", NailType.Shining, "P2 HP", "P3 HP");
                            // hacky patch for knight mod
                            var fsm = GameObject.Find("Boss Scene/Lace Boss2 New")?.LocateMyFSM("Control");
                            if (fsm is not null)
                            {
                                fsm.SendEvent("BATTLE START REFIGHT");
                            }
                        },
                        BeforeEnter = () => { PlayerData.instance.encounteredLaceTower = true;  },
                        OnExit = () => { },
                        // lace has custom intro
                        SkipTeleport = true,
                        ScaleHealth = ScaleToShiningNail
                    }
                }
            },
            new BossInfo
            {
                Name = "Silk Boss",
                JournalRecordName = "Silk Boss",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Grandmother",
                        SceneInfo = new GameManager.SceneLoadInfo { SceneName = "Cradle_03", EntryGateName = "right2"},
                        BeforeEnter = () =>
                        {

                        },
                        AfterEnter = () =>
                        {
                            ScaleTransitionHP("Silk Boss", "Phase Control", NailType.Shining,
                            "P1 HP",
                            "P2 HP",
                            "P3 HP",
                            "P4 HP",
                            "P5 HP",
                            "P6 HP");
                        },
                        OnExit = () =>
                        {
                            HeroController.instance.rb2d.linearVelocity = Vector2.zero;
                        },
                        AfterExit = () =>
                        {
                            GameCameras.instance.hudCamera.transform.Find("In-game/Anchor TL/Hud Canvas Offset/Hud Canvas").gameObject.LocateMyFSM("Slide Out").SendEvent("IN");
                            PlayerData.instance.isInvincible = false;
PopLogger.Log("did grandmother changes");
                        },
                        TransitionDelay = 0.0f, CustomSpawnPoint = new Vector2(38f, 134f),
                        ScaleHealth = ScaleToShiningNail
                    }
                }
            },
            new BossInfo
            {
                Name = "Lost Lace",
                JournalRecordName = "Lost Lace",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Lost Lace",
                        SceneInfo = new GameManager.SceneLoadInfo {
                            SceneName = "Abyss_Cocoon",
                            EntryGateName = "door_entry",
                            Visualization = GameManager.SceneLoadVisualizations.Default,
                            PreventCameraFadeOut = true
                         },
                        BeforeEnter = () =>
                        {
                            PlayerData.instance.EncounteredLostLace = true;
                        },
                        OnExit = () =>
                        {
                            GameObject.Find("Hornet Dummy")?.SetActive(false);
                        },
                        AfterExit = () =>
                        {
                            CoroutineUtil.WaitAndExecute(0.1f, () =>
                            {
                                GameObject.Find("Hornet Dummy")?.SetActive(false);
                            });
                        },
                        TransitionDelay = 0.0f
                    }
                }
            },

        new BossInfo
        {
            Name = "Shakra",
            JournalRecordName = "Shakra",
            Encounters = new List<Encounter>
            {
                new Encounter
                {
                    Name = "Shakra",
                    SceneInfo = new GameManager.SceneLoadInfo
                    {
                        SceneName = "Greymoor_08",
                        EntryGateName = "left2"
                    },
                    BeforeEnter = () =>
                    {
                        PlayerData.instance.mapperMentorConvo = true;
                        PlayerData.instance.mapperSparIntro = true;

                        var completion = PlayerData.instance.QuestCompletionData.GetData("Shakra Final Quest");
                        CacheStack<QuestCompletionData.Completion>.Cache(completion);
                        PlayerData.instance.QuestCompletionData.SetData("Shakra Final Quest", QuestCompletionData.Completed);
                    },
                    AfterEnter =  () =>
                    {
                        EventRegister.SendEvent("MAPPER CALL");
                        var fsm = GameObjectUtil.FindGameObjectFromScene("Mapper Spar NPC")?.LocateMyFSM("Dialogue");
                        if (fsm is null)
                        {
                            PopLogger.Log("start was null");
                            return;
                        }
                        IEnumerator WaitForState()
                        {
                            PopLogger.Log("waiting for state....");
                            yield return new WaitUntil(() => fsm.ActiveStateName == "Idle");
                            yield return new WaitForEndOfFrame();
                            fsm.SetState("Start Battle");
                        }
                        GameManager.instance.StartCoroutine(WaitForState());
                    },
                    OnExit = () =>
                    {
                        var prev_completion = CacheStack<QuestCompletionData.Completion>.Get();
                        PlayerData.instance.QuestCompletionData.SetData("Shakra Final Quest", prev_completion);
                    },
                    SpecialDeath = true,
                    TransitionDelay = 0.0f,
                    ScaleHealth = ScaleToShiningNail
                }
            }
        },
        new BossInfo
        {
            Name = "Zap Core Enemy",
            JournalRecordName = "Zap Core Enemy",
            Encounters = new List<Encounter>
            {
                new Encounter
                {
                    Name = "Voltvyrm",
                    SceneInfo = new GameManager.SceneLoadInfo
                    {
                        SceneName = "Coral_29",
                        EntryGateName = "left1"
                    },
                    SpecialDeath = true,
                    ScaleHealth = ScaleToHivesteelNail
                }
            }
        },
        new BossInfo
        {
            Name = "Garmond",
            JournalRecordName = "Garmond",
            Encounters = new List<Encounter>
            {
                new Encounter
                {
                    Name = "Garmond and Zaza",
                    SceneInfo =  new GameManager.SceneLoadInfo
                    {
                        SceneName = "Library_09",
                        EntryGateName = "left1",
                    },
                    AfterEnter = () =>
                    {
                        IEnumerator Wait()
                        {
                            var go = GameObjectUtil.FindGameObjectFromScene("Black Thread States/Normal World/Scene Control/Garmond Scene/Garmond Fighter/Citadel Library NPC");
                            if (go is null)
                            {
                                PopLogger.Log("garmond go was null");
                                yield break;
                            }
                            yield return new WaitUntil(() => go.activeSelf);
                            go.LocateMyFSM("Dialogue").SetState("Battle Start");
                            PopLogger.Log("set fsm to start battle");
                        }
                        GameManager.instance.StartCoroutine(Wait());
                    },
                    BeforeEnter = () =>
                    {
                        GameManager.instance.playerData.garmondInLibrary = true;
                    },
                    SpecialDeath = true,
                    TransitionDelay = 2.0f,
                    ScaleHealth = ScaleToShiningNail
                },
                new Encounter
                {
                    Name = "Lost Garmond",
                    SceneInfo = new GameManager.SceneLoadInfo
                    {
                        SceneName = "Coral_33",
                        EntryGateName = "right1"
                    },
                    BeforeEnter = () =>
                    {
                        CacheUtils.CachePlayerDataBools(nameof(PlayerData.instance.blackThreadWorld));
                        PlayerData.instance.blackThreadWorld = true;
                    },
                    OnExit = () =>
                    {
                        CacheUtils.Restore();
                    },
                    CustomSpawnPoint = new Vector2(41f, 62f)
                }
            }
        },
            new BossInfo //todo refacor this out of here
            {
                Name = "Bench",
                JournalRecordName  = "Bench",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Bench",
                        SceneInfo = new GameManager.SceneLoadInfo
                        {
                            SceneName = "Belltown_Room_Spare",
                            EntryGateName = "left1"
                        },
                        BeforeEnter = () =>
                        {
                            PlayerData.instance.BelltownFurnishingDesk = true;
                            PlayerData.instance.BelltownFurnishingFairyLights = true;
                            PlayerData.instance.BelltownFurnishingGramaphone = true;
                            PlayerData.instance.BelltownFurnishingSpa = true;
                            PlayerData.instance.BelltownFurnishingSpaAvailable = true;
                        }, TransitionDelay = 0.0f
                    }
                }
            },
            new BossInfo
            {
                Name = "Blue Assistant",
                JournalRecordName = "Blue Assistant",
                Encounters = new List<Encounter>
                {
                    new Encounter
                    {
                        Name = "Zango",
                        SceneInfo = new GameManager.SceneLoadInfo
                        {
                            SceneName = "Crawl_10",
                            EntryGateName = "right1"
                        },
                        BeforeEnter = () =>
                        {
                            CacheUtils.CachePlayerDataBools(
                            nameof(PlayerData.instance.BlueScientistDead),
                            nameof(PlayerData.instance.blackThreadWorld)
                            );
                            PlayerData.instance.blackThreadWorld = true;
                            if (SceneData.instance.persistentBools.scenes.TryGetValue("Crawl_10", out var scene_data))
                            {
                                if (scene_data.TryGetValue("Blue Assistant", out var defeatedZango))
                                {
                                    defeatedZango.Value = false;
                                }
                            }
                        },
                        OnExit = () =>
                        {
                           CacheUtils.Restore();
                        },
                        TransitionDelay = 3.0f,
                        CustomSpawnPoint = new Vector2(32f, 8f)
                    }
                }
            }
        };

        public static Dictionary<string, BossInfo> BossInfoByName = BossInfos.ToDictionary(x => x.Name, x => x);

        public static HashSet<string> ValidRecords => BossInfos.Select(x => x.JournalRecordName).ToHashSet();

        public static List<Encounter> AllEncounter => BossInfos.SelectMany(x => x.Encounters).ToList();

        public static Dictionary<string, Encounter> EncounterByName = AllEncounter.ToDictionary(x => x.Name, x => x);

        internal static bool HasSecondEncounter(string name)
        {
            return name switch
            {
                "Mossbone Mother" => true,
                "Lace" => true,
                "Coral Conch Driller Giant" => true,
                "Garmond" => true,
                "Bone Flyer Giant" => true,
                _ => false
            };
        }

        internal static (bool, bool) GetMultipleEncounterInfo(string name)
        {
            if (PlayerData.instance is null)
            {
                PopLogger.LogError($"player data instance was null while looking up {name}");
                return (false, false);
            }
            return name switch
            {
                "Mossbone Mother" => (PlayerData.instance.defeatedMossMother, true),
                "Lace" => (PlayerData.instance.defeatedLace1, PlayerData.instance.defeatedLaceTower),
                "Coral Conch Driller Giant" => (PlayerData.instance.defeatedCoralDrillerSolo, PlayerData.instance.defeatedCoralDrillers),
                "Garmond" => (true, PlayerData.instance.garmondBlackThreadDefeated),
                "Bone Flyer Giant" => (PlayerData.instance.defeatedBoneFlyerGiant, PlayerData.instance.defeatedBoneFlyerGiantGolemScene),
                _ => (false, false)
            };
        }
    }
}