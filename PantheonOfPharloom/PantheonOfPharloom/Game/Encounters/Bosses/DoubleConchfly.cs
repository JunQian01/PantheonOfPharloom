using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class DoubleConchfly : BossEncounter
    {
        protected override BossScaling BossScaling => BossScaling.Shining;
        
        public static EncounterDefinition Definition => new()
        {
            Name = "Double Conchfly",
            Scene = "Coral_11",
            Marker = "left1",
            TransitionDelay = 0.0f,
            CustomSpawnPoint = new Vector2(60f, 15f),
            ComponentType = typeof(DoubleConchfly)
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;

        protected override IEncounterCompletedNotification CreateCompletetionNotifier()
        {
            return gameObject.AddComponent<ConchflyDeadNotification>();
        }
    }
}
