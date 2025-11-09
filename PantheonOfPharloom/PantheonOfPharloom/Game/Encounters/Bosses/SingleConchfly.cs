using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class SingleConchfly : BossEncounter
    {
        public static EncounterDefinition Definition => new()
        {
            Name = "Single Conchfly",
            Scene = "Coral_27",
            Marker = "left1",
            CustomSpawnPoint = new Vector2(20f, 34f),
            ComponentType = typeof(SingleConchfly)
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;

        protected override IEncounterCompletedNotification CreateCompletetionNotifier()
        {
            return gameObject.AddComponent<SingleConchflyDeadNotification>();
        }
    }
}
