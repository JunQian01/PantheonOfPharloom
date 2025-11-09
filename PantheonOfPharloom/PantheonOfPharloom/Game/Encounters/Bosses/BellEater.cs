using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class BellEater : BossEncounter
    {
        protected override string[] BossPaths => new[] { "Boss Scene/Giant Centipede Butt", "Boss Scene/Giant Centipede Head" };
        
        public static EncounterDefinition Definition => new()
        {
            Name = "Bell Eater",
            Scene = "Bellway_Centipede_Arena",
            Marker = "top1",
            TransitionDelay = 0.0f,
            ComponentType = typeof(BellEater)
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;

        protected override IEncounterCompletedNotification CreateCompletetionNotifier()
        {
            return gameObject.AddComponent<BelleaterDeadNotification>();
        }
    }
}
