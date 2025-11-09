using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class BellBeast : BossEncounter
    {
        protected override BossScaling BossScaling => BossScaling.Sharpened;
        protected override string[] BossPaths => new[] { "Boss Scene/Bone Beast" };
        
        public static EncounterDefinition Definition => new()
        {
            Name = "Bell Beast",
            Scene = "Bone_05",
            Marker = "left1",
            CustomSpawnPoint = new Vector2(83f, 4f),
            ComponentType = typeof(BellBeast),
            SetupBeforeEnter = () =>
            {
                PlayerData.instance.defeatedBellBeast = false;
                PlayerData.instance.encounteredBellBeast = true;
            },
            TeardownAfterExit = () =>
            {
                PlayerData.instance.defeatedBellBeast = true;
            }
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;

        public override void ScaleHp()
        {
            base.ScaleHp();
            BossUtil.ScaleTransitionHP("Boss Scene/Bone Beast", "Control", BossScaling, "P2 HP");
        }
    }
}
