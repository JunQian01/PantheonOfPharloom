using System;
using System.Collections.Generic;
using System.Linq;

namespace  PantheonOfPharloom
{
    public struct Encounter
    {
        public string Name { get; init; }
        public GameManager.SceneLoadInfo SceneInfo { get; init; }
        public Action OnEnter { get; init; }
        public Action OnExit { get; init; }

        public bool IsSafe { get; init; }
    }

    public struct BossInfo
    {
        public string Name { get; init; }
        public string JournalRecordName { get; init; }
        public List<Encounter> Encounters { get; init; }
    }

    public static class BossRegistry
    {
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
                        SceneInfo = new GameManager.SceneLoadInfo { },
                        OnEnter = () => { },
                        OnExit = () => { }
                    }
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
                        SceneInfo = new GameManager.SceneLoadInfo { },
                        OnEnter = () => { },
                        OnExit = () => { }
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
                        Name = "Bitchass Fly",
                        SceneInfo = new GameManager.SceneLoadInfo { 
                            SceneName = "Ant_19",
                            EntryGateName = "left1",
                            Visualization = GameManager.SceneLoadVisualizations.Default,
                            PreventCameraFadeOut = false
                        },
                        OnEnter = () => { 
                            PlayerData.instance.defeatedBoneFlyerGiant = false;
                        },
                        OnExit = () => {
                            PlayerData.instance.defeatedBoneFlyerGiant = true;
                        }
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
                        SceneInfo = new GameManager.SceneLoadInfo { },
                        OnEnter = () => { },
                        OnExit = () => { }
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
                        SceneInfo = new GameManager.SceneLoadInfo { },
                        OnEnter = () => { },
                        OnExit = () => { }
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
                        SceneInfo = new GameManager.SceneLoadInfo { },
                        OnEnter = () => { },
                        OnExit = () => { }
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
                        SceneInfo = new GameManager.SceneLoadInfo { },
                        OnEnter = () => { },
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
                        OnEnter = () => { PlayerData.instance.defeatedAntQueen = false; },
                        OnExit = () => { PlayerData.instance.defeatedAntQueen = true; }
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
                        OnEnter = () => { PlayerData.instance.defeatedVampireGnatBoss = false; },
                        OnExit = () => { PlayerData.instance.defeatedVampireGnatBoss = true; }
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
                        SceneInfo = new GameManager.SceneLoadInfo { },
                        OnEnter = () => { },
                        OnExit = () => { }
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
                        SceneInfo = new GameManager.SceneLoadInfo { },
                        OnEnter = () => { },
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
                        SceneInfo = new GameManager.SceneLoadInfo { },
                        OnEnter = () => { },
                        OnExit = () => { }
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
                        SceneInfo = new GameManager.SceneLoadInfo { },
                        OnEnter = () => { },
                        OnExit = () => { }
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
                        SceneInfo = new GameManager.SceneLoadInfo { },
                        OnEnter = () => { },
                        OnExit = () => { }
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
                        SceneInfo = new GameManager.SceneLoadInfo { },
                        OnEnter = () => { },
                        OnExit = () => { }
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
                        SceneInfo = new GameManager.SceneLoadInfo { },
                        OnEnter = () => { },
                        OnExit = () => { }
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
                        SceneInfo = new GameManager.SceneLoadInfo { },
                        OnEnter = () => { },
                        OnExit = () => { }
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
                        Name = "Single Conchfly",
                        SceneInfo = new GameManager.SceneLoadInfo { },
                        OnEnter = () => { },
                        OnExit = () => { }
                    },
                    new Encounter
                    {
                        Name = "Double Conchfly",
                        SceneInfo = new GameManager.SceneLoadInfo { },
                        OnEnter = () => { },
                        OnExit = () => { }
                    }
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
                        SceneInfo = new GameManager.SceneLoadInfo { },
                        OnEnter = () => { },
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
                        SceneInfo = new GameManager.SceneLoadInfo { },
                        OnEnter = () => { },
                        OnExit = () => { }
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
                        SceneInfo = new GameManager.SceneLoadInfo { },
                        OnEnter = () => { },
                        OnExit = () => { }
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
                        SceneInfo = new GameManager.SceneLoadInfo { },
                        OnEnter = () => { },
                        OnExit = () => { }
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
                        SceneInfo = new GameManager.SceneLoadInfo { },
                        OnEnter = () => { },
                        OnExit = () => { }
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
                        SceneInfo = new GameManager.SceneLoadInfo { },
                        OnEnter = () => { },
                        OnExit = () => { }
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
                        SceneInfo = new GameManager.SceneLoadInfo { },
                        OnEnter = () => { },
                        OnExit = () => { }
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
                        SceneInfo = new GameManager.SceneLoadInfo { },
                        OnEnter = () => { },
                        OnExit = () => { }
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
                        SceneInfo = new GameManager.SceneLoadInfo { },
                        OnEnter = () => { },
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
                        SceneInfo = new GameManager.SceneLoadInfo { },
                        OnEnter = () => { },
                        OnExit = () => { }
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
                        SceneInfo = new GameManager.SceneLoadInfo { },
                        OnEnter = () => { },
                        OnExit = () => { }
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
                        SceneInfo = new GameManager.SceneLoadInfo { },
                        OnEnter = () => { },
                        OnExit = () => { }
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
                        Name = "Window",
                        SceneInfo = new GameManager.SceneLoadInfo { },
                        OnEnter = () => { },
                        OnExit = () => { }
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
                        SceneInfo = new GameManager.SceneLoadInfo { },
                        OnEnter = () => { },
                        OnExit = () => { }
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
                        SceneInfo = new GameManager.SceneLoadInfo { },
                        OnEnter = () => { },
                        OnExit = () => { }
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
                        SceneInfo = new GameManager.SceneLoadInfo { },
                        OnEnter = () => { },
                        OnExit = () => { }
                    },
                    new Encounter
                    {
                        Name = "Flower Lace",
                        SceneInfo = new GameManager.SceneLoadInfo { },
                        OnEnter = () => { },
                        OnExit = () => { }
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
                        SceneInfo = new GameManager.SceneLoadInfo { },
                        OnEnter = () => { },
                        OnExit = () => { }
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
                        OnEnter = () => { },
                        OnExit = () => { }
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
                _ => false
            };
        }
    }
}