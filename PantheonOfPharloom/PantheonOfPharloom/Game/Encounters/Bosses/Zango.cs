using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class Zango : BossEncounter
    {
        public static EncounterDefinition Definition => new()
        {
            Name = "Zango",
            Scene = "Crawl_10",
            Marker = "right1",
            TransitionDelay = 3.0f,
            CustomSpawnPoint = new Vector2(32f, 8f),
            ComponentType = typeof(Zango),
            SetupBeforeEnter = () =>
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
            TeardownAfterExit = () =>
            {
                CacheUtils.Restore();
            }
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;
    }
}
