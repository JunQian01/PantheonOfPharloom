using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class Palestag : BossEncounter
    {
        public static EncounterDefinition Definition => new()
        {
            Name = "Palestag",
            Scene = "Clover_19",
            Marker = "left1",
            ComponentType = typeof(Palestag)
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;
    }
}
