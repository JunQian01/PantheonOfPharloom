using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class FirstSinner : BossEncounter
    {
        protected override BossScaling BossScaling => BossScaling.Shining;
        
        public static EncounterDefinition Definition => new()
        {
            Name = "First Sinner",
            Scene = "Slab_10b",
            Marker = "left1",
            CustomSpawnPoint = new Vector2(38f, 10f),
            TransitionDelay = 0.0f,
            ComponentType = typeof(FirstSinner)
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;

        public override void OnPlayerEnter()
        {
            base.OnPlayerEnter();
            BossUtil.ScaleTransitionHP("Boss Scene/First Weaver", "Control", BossScaling, "HP", "Can Bind HP", "P2 HP", "Max HP");
        }

        protected override IEncounterCompletedNotification CreateCompletetionNotifier()
        {
            return gameObject.AddComponent<FirstSinnerDeadNotification>();
        }
    }
}
