using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class LostGarmond : BossEncounter
    {
        public static EncounterDefinition Definition => new()
        {
            Name = "Lost Garmond",
            Scene = "Coral_33",
            Marker = "right1",
            CustomSpawnPoint = new Vector2(41f, 62f),
            ComponentType = typeof(LostGarmond),
            SetupBeforeEnter = () =>
            {
                CacheUtils.CachePlayerDataBools(nameof(PlayerData.instance.blackThreadWorld));
                PlayerData.instance.blackThreadWorld = true;
            },
            TeardownAfterExit = () =>
            {
                CacheUtils.Restore();
            }
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;
    }
}
