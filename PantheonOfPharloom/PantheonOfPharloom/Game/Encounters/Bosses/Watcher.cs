using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class Watcher : BossEncounter
    {
        public static EncounterDefinition Definition => new()
        {
            Name = "Watcher",
            Scene = "Coral_39",
            Marker = "right1",
            ComponentType = typeof(Watcher)
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;
    }
}
