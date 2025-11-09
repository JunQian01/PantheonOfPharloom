using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class Moorwing : BossEncounter
    {
        protected override BossScaling BossScaling => BossScaling.Sharpened;
        protected override string[] BossPaths => new[] { "Vampire Gnat Scene/Vampire Gnat" };
        
        public static EncounterDefinition Definition => new()
        {
            Name = "Moorwing",
            Scene = "Greymoor_08",
            Marker = "top1",
            ComponentType = typeof(Moorwing),
            SetupBeforeEnter = () =>
            {
                PlayerData.instance.defeatedVampireGnatBoss = false;
            },
            TeardownAfterExit = () =>
            {
                PlayerData.instance.defeatedVampireGnatBoss = true;
            }
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;

        public override void OnPlayerEnter()
        {
            base.OnPlayerEnter();
            BossUtil.ScaleTransitionHP("Vampire Gnat Scene/Vampire Gnat", "Control", BossScaling, "P2 HP");
        }
    }
}
