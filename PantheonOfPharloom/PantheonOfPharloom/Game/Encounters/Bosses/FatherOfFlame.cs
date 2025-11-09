using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class FatherOfFlame : BossEncounter
    {
        public static EncounterDefinition Definition => new()
        {
            Name = "Father of Flame",
            Scene = "Belltown_08",
            Marker = "right1",
            TransitionDelay = 0.0f,
            CustomSpawnPoint = new Vector2(67f, 12f),
            ComponentType = typeof(FatherOfFlame)
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;

        protected override IEncounterCompletedNotification CreateCompletetionNotifier()
        {
            return gameObject.AddComponent<FatherDeadNotification>();
        }
    }
}
