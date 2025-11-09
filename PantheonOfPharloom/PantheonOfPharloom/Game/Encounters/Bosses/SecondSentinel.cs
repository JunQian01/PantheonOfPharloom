using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class SecondSentinel : BossEncounter
    {
        protected override BossScaling BossScaling => BossScaling.Shining;
        
        public static EncounterDefinition Definition => new()
        {
            Name = "Second Sentinel",
            Scene = "Hang_17b",
            Marker = "left1",
            CustomSpawnPoint = new Vector2(32f, 5f),
            ComponentType = typeof(SecondSentinel)
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;
    }
}
