using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class ChefLugoli : BossEncounter
    {
        protected override BossScaling BossScaling => BossScaling.Shining;
        
        public static EncounterDefinition Definition => new()
        {
            Name = "Chef Lugoli",
            Scene = "Dust_Chef",
            Marker = "left1",
            ComponentType = typeof(ChefLugoli)
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;
    }
}
