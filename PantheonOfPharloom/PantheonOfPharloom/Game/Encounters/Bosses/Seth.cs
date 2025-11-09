using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class Seth : BossEncounter
    {
        public static EncounterDefinition Definition => new()
        {
            Name = "Seth",
            Scene = "Shellwood_22",
            Marker = "right1",
            CustomSpawnPoint = new Vector2(121f, 7f),
            ComponentType = typeof(Seth)
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;
    }
}
