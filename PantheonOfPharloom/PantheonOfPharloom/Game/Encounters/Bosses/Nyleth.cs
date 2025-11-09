using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class Nyleth : BossEncounter
    {
        public static EncounterDefinition Definition => new()
        {
            Name = "Nyleth",
            Scene = "Shellwood_11b_Memory",
            Marker = "door_wakeInMemory",
            CustomSpawnPoint = new Vector2(18f, 110f),
            ComponentType = typeof(Nyleth)
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;
    }
}
