using System;
using System.IO;
using System.Linq;
using System.Reflection;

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
        "Fire Lace",
        "Fourth Chorus",
        "Savage Beastfly",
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
        "Cogwork Dancers",
        "Trobbio",
        "Father of Flame",
        "Chef Lugoli",
        "Broodmother",
        "Groal",
        "Bench",
        "Signis & Gron",
        "Second Sentinel",
        "Unravelled",
        "First Sinner",
        "Flower Lace",
        "Grandmother"
    };

    private static readonly string[] _defaultAbyssBosses =
    {
        "Bell Eater",
        "Crawfather",
        "Gurr",
        "Single Conchfly",
        "Palestag",
        "Watcher",
        "Pinstress",
        "Tormented Trobbio",
        "Bench",
        "Seth",
        "Nyleth",
        "Khann",
        "Clover Dancer",
        "Kramelita",
        "Lost Lace"
    };

    private static string[] PharloomBosses;
    private static string[] CitadelBosses;
    private static string[] AbyssBosses;
    private static string[] SilksongBosses;

    public static void Initialize()
    {
        PharloomBosses = LoadBossList("act1.txt", _defaultPharloomBosses);
        CitadelBosses  = LoadBossList("act2.txt", _defaultCitadelBosses);
        AbyssBosses    = LoadBossList("act3.txt", _defaultAbyssBosses);

        SilksongBosses = PharloomBosses
            .Concat(new[] { "Bench" })
            .Concat(CitadelBosses)
            .Concat(new[] { "Bench" })
            .Concat(AbyssBosses)
            .ToArray();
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

    public static Encounter[] PharloomEncounters => PharloomBosses.Select(x => BossRegistry.EncounterByName[x]).ToArray();
    public static Encounter[] CitadelEncounters  => CitadelBosses.Select(x => BossRegistry.EncounterByName[x]).ToArray();
    public static Encounter[] AbyssEncounters    => AbyssBosses.Select(x => BossRegistry.EncounterByName[x]).ToArray();
    public static Encounter[] SilksongEncounters => SilksongBosses.Select(x => BossRegistry.EncounterByName[x]).ToArray();
} 
} 