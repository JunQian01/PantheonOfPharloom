using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class SisterSplinter : BossEncounter
    {
        protected override BossScaling BossScaling => BossScaling.Sharpened;
        protected override string[] BossPaths => new[] { "Boss Scene Parent/Boss Scene/Splinter Queen" };
        
        public static EncounterDefinition Definition => new()
        {
            Name = "Sister Splinter",
            Scene = "Shellwood_18",
            Marker = "right1",
            ComponentType = typeof(SisterSplinter)
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;

        public override void OnPlayerEnter()
        {
            base.OnPlayerEnter();
            BossUtil.ScaleTransitionHP("Boss Scene Parent/Boss Scene/Splinter Queen", "Control", BossScaling,
                "HP",
                "P2 HP",
                "P3 HP"
            );
        }
    }
}
