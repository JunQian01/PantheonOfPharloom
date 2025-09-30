using System;
using System.Collections.Generic;
using System.Linq;

namespace  PantheonOfPharloom
{
    public struct BossInfo
    {
        public string Name { get; init; }
        public string JournalRecordName { get; init; }

        public GameManager.SceneLoadInfo SceneInfo { get; init; }

        public Action OnEnter { get; init; }
        public Action OnExit { get; init; }
    };

    public static class BossRegistry
    {

        public static List<BossInfo> BossInfos = new()
        {
            new BossInfo { Name = "Mossbone Mother", JournalRecordName = "Mossbone Mother", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Skull King", JournalRecordName = "Skull King", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Bone Flyer Giant", JournalRecordName = "Bone Flyer Giant", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Bone Beast", JournalRecordName = "Bone Beast", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Dock Guard Thrower", JournalRecordName = "Dock Guard Thrower", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Song Golem", JournalRecordName = "Song Golem", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Bone Hunter Throw", JournalRecordName = "Bone Hunter Throw", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Bone Hunter Trapper", JournalRecordName = "Bone Hunter Trapper", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Hunter Queen", JournalRecordName = "Hunter Queen", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Vampire Gnat", JournalRecordName = "Vampire Gnat", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Wisp Pyre Effigy", JournalRecordName = "Wisp Pyre Effigy", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Crawfather", JournalRecordName = "Crawfather", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Roachkeeper Chef", JournalRecordName = "Roachkeeper Chef", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Swamp Shaman", JournalRecordName = "Swamp Shaman", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Splinter Queen", JournalRecordName = "Splinter Queen", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Seth", JournalRecordName = "Seth", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Flower Queen", JournalRecordName = "Flower Queen", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Last Judge", JournalRecordName = "Last Judge", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Coral Conch Driller Giant", JournalRecordName = "Coral Conch Driller Giant", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Coral Warrior Grey", JournalRecordName = "Coral Warrior Grey", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Coral King", JournalRecordName = "Coral King", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Song Knight", JournalRecordName = "Song Knight", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Conductor Boss", JournalRecordName = "Conductor Boss", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Clockwork Dancer", JournalRecordName = "Clockwork Dancer", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Trobbio", JournalRecordName = "Trobbio", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Tormented Trobbio", JournalRecordName = "Tormented Trobbio", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Slab Fly Broodmother", JournalRecordName = "Slab Fly Broodmother", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Cloverstag White", JournalRecordName = "Cloverstag White", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Clover Dancer", JournalRecordName = "Clover Dancer", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Giant Centipede", JournalRecordName = "Giant Centipede", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Pinstress Boss", JournalRecordName = "Pinstress Boss", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Spinner Boss", JournalRecordName = "Spinner Boss", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "First Weaver", JournalRecordName = "First Weaver", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Phantom", JournalRecordName = "Phantom", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Lace", JournalRecordName = "Lace", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Silk Boss", JournalRecordName = "Silk Boss", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } },
            new BossInfo { Name = "Lost Lace", JournalRecordName = "Lost Lace", SceneInfo = new GameManager.SceneLoadInfo { }, OnEnter = () => { }, OnExit = () => { } }
        };
        public static HashSet<string> ValidRecords => BossInfos.Select(x => x.JournalRecordName).ToHashSet();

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