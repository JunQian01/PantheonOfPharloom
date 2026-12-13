using System;
using System.IO;
using System.Linq;
using System.Reflection;
using PantheonOfPharloom.Game;

namespace PantheonOfPharloom
{
    public static class BossLists
    {
        private static readonly string BossListsDir = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "boss_list");

        private static readonly string[] _defaultPharloomBosses =
        {
        "Moss Mother",
        "Skull Tyrant",
        "Bell Beast",
        "Savage Beastfly",
        "Fourth Chorus",
        "Fire Lace",
        "Bench",
        "Double Conchfly",
        "Moorwing",
        "Sister Splinter",
        "Widow",
        "Phantom",
        "Last Judge"
    };

        private static readonly string[] _defaultCitadelBosses =
        {
        "Garmond and Zaza",
        "Cogwork Dancers",
        "Trobbio",
        "Chef Lugoli",
        "Broodmother",
        "Groal",
        "Bench",
        "Moss Mother 2",
        "Single Conchfly",
        "Zango",
        "Voltvyrm",
        "Savage Beastfly 2",
        "Shakra",
        "Bench",
        "Father of Flame",
        "Signis & Gron",
        "Second Sentinel",
        "Unravelled",
        "Flower Lace",
        "First Sinner",
    };

        private static readonly string[] _defaultAbyssBosses =
        {
        "Bell Eater",
        "Crawfather",
        "Gurr",
        "Lost Garmond",
        "Pinstress",
        "Watcher",
        "Tormented Trobbio",
        "Bench",
        "Palestag",
        "Clover Dancer",
        "Seth",
        "Nyleth",
        "Khann",
        "Kramelita",
        "Bench",
        "Grandmother",
        "Lost Lace"
    };

        private static readonly string[] _defaultSeaOfSorrowBosses =
        {
        "Captain Blueblood",
        "Abersham",
        "Plasmalax",
        "Dreadclaw",
        "Plasmidia"
    };

        private static readonly string[] PharloomBosses = _defaultPharloomBosses;
        private static readonly string[] CitadelBosses = _defaultCitadelBosses;
        private static readonly string[] AbyssBosses = _defaultAbyssBosses;
        // DLC bosses are part of the full roster (selectable in the Bosses menu, available in
        // the [Boss Order] dropdown and [Boss Scaling] config) but not in the three default pantheons.
        private static readonly string[] SeaOfSorrowBosses = _defaultSeaOfSorrowBosses;
        private static readonly string[] SilksongBosses;

        /// <summary>
        /// All unique boss names across all encounters, sorted alphabetically
        /// </summary>
        public static readonly string[] AllBossNames;

        static BossLists()
        {
            SilksongBosses = [.. PharloomBosses, "Bench", .. CitadelBosses, "Bench", .. AbyssBosses, .. SeaOfSorrowBosses];

            // Create list of all unique boss names
            AllBossNames = SilksongBosses.Distinct().OrderBy(name => name).ToArray();
        }

        public static void Initialize()
        {
        }

        static EncounterDefinition GetEncounterByName(string name, bool is_void)
        {
            if (is_void && BossRegistry.EncounterDefinitionByName.TryGetValue(name + " (Void)", out var definition))
            {
                return definition;
            }

            return BossRegistry.GetEncounterByName(name);
        }

        private static string[] LoadBossList(string fileName, string[] fallback)
        {
            string filePath = Path.Combine(BossListsDir, fileName);
            PopLogger.Log($"trying to find file path: {filePath}");
            if (!File.Exists(filePath))
                return fallback;

            try
            {
                var lines = File.ReadAllLines(filePath)
                    .Select(l => l.Trim())
                    .Where(l => !string.IsNullOrEmpty(l) && !l.StartsWith("#"))
                    .ToArray();

                return lines.Length > 0 ? lines : fallback;
            }
            catch
            {
                return fallback;
            }
        }

        public static EncounterDefinition[] PharloomEncounters(bool is_void = false) => PharloomBosses.Select(x => GetEncounterByName(x, is_void)).ToArray();
        public static EncounterDefinition[] CitadelEncounters(bool is_void = false) => CitadelBosses.Select(x => GetEncounterByName(x, is_void)).ToArray();
        public static EncounterDefinition[] AbyssEncounters(bool is_void = false) => AbyssBosses.Select(x => GetEncounterByName(x, is_void)).ToArray();
        public static EncounterDefinition[] SeaOfSorrowEncounters(bool is_void = false) => SeaOfSorrowBosses.Select(x => GetEncounterByName(x, is_void)).ToArray();
        public static EncounterDefinition[] SilksongEncounters(bool is_void = false) => SilksongBosses.Select(x => GetEncounterByName(x, is_void)).ToArray();
    }
}