using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class CogworkDancers : BossEncounter
    {
        protected override BossScaling BossScaling => BossScaling.Sharpened;
        
        public static EncounterDefinition Definition => new()
        {
            Name = "Cogwork Dancers",
            Scene = "Cog_Dancers",
            Marker = "left1",
            TransitionDelay = 0.0f,
            ComponentType = typeof(CogworkDancers)
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;

        public override void OnPlayerEnter()
        {
            base.OnPlayerEnter();
            BossUtil.ScaleTransitionHP("Dancer Control", "Control", BossScaling,
                "Phase 1 HP",
                "Phase 2 HP",
                "Phase 3 HP",
                "Phase 4 HP"
            );
        }

        protected override IEncounterCompletedNotification CreateCompletetionNotifier()
        {
            return gameObject.AddComponent<CogworkDancersDeadNotification>();
        }
    }
}
