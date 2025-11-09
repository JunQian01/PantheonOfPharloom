using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class Trobbio : BossEncounter
    {
        protected override BossScaling BossScaling => BossScaling.Shining;
        protected override BossDeathDetectionType BossDeathDetectionType => BossDeathDetectionType.ZeroHp;
        protected override string[] BossPaths => new[] { "Grand Stage Scene/Boss Scene Trobbio/Trobbio" };
        
        public static EncounterDefinition Definition => new()
        {
            Name = "Trobbio",
            Scene = "Library_13",
            Marker = "left1",
            ComponentType = typeof(Trobbio),
            SetupBeforeEnter = () =>
            {
                PlayerData.instance.encounteredTrobbio = true;
            }
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;

        public override void OnPlayerEnter()
        {
            base.OnPlayerEnter();
            BossUtil.ScaleTransitionHP("Grand Stage Scene/Boss Scene Trobbio/Trobbio", "Control", BossScaling, "P2 HP");
        }
    }
}
