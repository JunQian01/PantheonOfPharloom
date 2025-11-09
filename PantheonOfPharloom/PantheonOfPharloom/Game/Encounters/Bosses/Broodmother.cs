using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class Broodmother : BossEncounter
    {
        public static EncounterDefinition Definition => new()
        {
            Name = "Broodmother",
            Scene = "Slab_16b",
            Marker = "left1",
            CustomSpawnPoint = new Vector2(60f, 6f),
            ComponentType = typeof(Broodmother)
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;
    }
}
