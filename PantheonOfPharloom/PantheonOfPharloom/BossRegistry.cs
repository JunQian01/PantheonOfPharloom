using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GenericVariableExtension;
using HutongGames.PlayMaker.Actions;
using PantheonOfPharloom.Game;
using PantheonOfPharloom.Game.Encounters;
using PantheonOfPharloom.Game.Encounters.Benches;
using PantheonOfPharloom.Game.Encounters.Bosses;
using TMProOld;
using UnityEngine;


namespace PantheonOfPharloom
{
    public readonly struct BossInfo
    {
        public string JournalRecordName { get; init; }
        public List<EncounterDefinition> Encounters { get; init; }
    }

    public static class BossRegistry
    {

        public static List<BossInfo> BossInfos =
        [
            new BossInfo
            {
                JournalRecordName = "Mossbone Mother",
                Encounters =
                [
                    MossMother1.Definition,
                    MossMother2.Definition
                ]
            },
            new BossInfo
            {
                JournalRecordName = "Skull King",
                Encounters = [SkullKing.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Bone Beast",
                Encounters = [BellBeast.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Dock Guard Thrower",
                Encounters = [SignisAndGron.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Bone Flyer Giant",
                Encounters = [SavageBeastfly1.Definition, SavageBeastfly2.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Song Golem",
                Encounters = [FourthChorus.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Bone Hunter Trapper",
                Encounters = [Gurr.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Hunter Queen",
                Encounters = [Kramelita.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Vampire Gnat",
                Encounters = [Moorwing.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Wisp Pyre Effigy",
                Encounters = [FatherOfFlame.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Crawfather",
                Encounters = [Crawfather.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Roachkeeper Chef",
                Encounters = [ChefLugoli.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Swamp Shaman",
                Encounters = [Groal.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Splinter Queen",
                Encounters = [SisterSplinter.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Seth",
                Encounters = [Seth.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Flower Queen",
                Encounters = [Nyleth.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Last Judge",
                Encounters = [LastJudge.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Coral Conch Driller Giant",
                Encounters = [DoubleConchfly.Definition, SingleConchfly.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Coral Warrior Grey",
                Encounters = [Watcher.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Coral King",
                Encounters = [Khann.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Song Knight",
                Encounters = [SecondSentinel.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Conductor Boss",
                Encounters = [Unravelled.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Clockwork Dancer",
                Encounters = [CogworkDancers.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Trobbio",
                Encounters = [Trobbio.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Tormented Trobbio",
                Encounters = [TormentedTrobbio.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Slab Fly Broodmother",
                Encounters = [Broodmother.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Cloverstag White",
                Encounters = [Palestag.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Clover Dancer",
                Encounters = [CloverDancer.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Giant Centipede",
                Encounters = [BellEater.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Pinstress Boss",
                Encounters = [Pinstress.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Spinner Boss",
                Encounters = [Widow.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "First Weaver",
                Encounters = [FirstSinner.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Phantom",
                Encounters = [Phantom.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Lace",
                Encounters = [FireLace.Definition, FlowerLace.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Silk Boss",
                Encounters = [Grandmother.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Lost Lace",
                Encounters = [LostLace.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Shakra",
                Encounters = [Shakra.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Zap Core Enemy",
                Encounters = [Voltvyrm.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Garmond",
                Encounters = [GarmondAndZaza.Definition, LostGarmond.Definition]
            },
            // TODO: this should be not be here
            new BossInfo
            {
                JournalRecordName = "Bench",
                Encounters = [Bench.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Blue Assistant",
                Encounters = [Zango.Definition]
            },
            // Sea of Sorrow DLC bosses (game build 2026-12-11)
            new BossInfo
            {
                JournalRecordName = "Gull Boss",
                Encounters = [Abersham.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Pirate Boss",
                Encounters = [CaptainBlueblood.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Pirate Boss Kelp",
                Encounters = [Dreadclaw.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Blueblood Whale",
                Encounters = [Plasmalax.Definition]
            },
            new BossInfo
            {
                JournalRecordName = "Blueblood Angel",
                Encounters = [Plasmidia.Definition]
            }
        ];

        public static Dictionary<string, BossInfo> BossInfoByName = BossInfos.ToDictionary(x => x.JournalRecordName, x => x);
        public static HashSet<string> ValidRecords = [.. BossInfos.Select(x => x.JournalRecordName)];

        // Sea of Sorrow DLC journal records. Pre-DLC saves (including the bundled 100% save)
        // have no kill counts for these, so they would never show up in the Bosses menu.
        public static HashSet<string> SeaOfSorrowRecords =
        [
            "Gull Boss",
            "Pirate Boss",
            "Pirate Boss Kelp",
            "Blueblood Whale",
            "Blueblood Angel"
        ];

        // Note: AllEncounter and EncounterByName are deprecated with the new V2 system
        // Use BossInfosV2 directly to get Type information for encounters

        private static Dictionary<string, EncounterDefinition> _encounterDefinitionCache;

        public static Dictionary<string, EncounterDefinition> EncounterDefinitionByName
        {
            get
            {
                if (_encounterDefinitionCache == null)
                {
                    _encounterDefinitionCache = [];
                    foreach (var bossInfo in BossInfos)
                    {
                        foreach (var encounterDefinition in bossInfo.Encounters)
                        {
                            _encounterDefinitionCache[encounterDefinition.Name] = encounterDefinition;
                        }
                    }
                }
                return _encounterDefinitionCache;
            }
        }

        public static EncounterDefinition GetEncounterByName(string name)
        {
            if (!EncounterDefinitionByName.TryGetValue(name, out var definition))
            {
                throw new KeyNotFoundException($"No encounter found with name: {name}");
            }
            return definition;
        }

        public static bool HasSecondEncounter(string name)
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

        public static bool HasVoidVersion(string name)
        {
            return name switch
            {
                "Mossbone Mother" => true,
                "Bone Flyer Giant" => true,
                "Skull King" => true,
                "Chef Lugoli" => true,
                "Vampire Gnat" => true,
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