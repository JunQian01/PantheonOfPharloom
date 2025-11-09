using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class FireLace : BossEncounter
    {
        protected override BossScaling BossScaling => BossScaling.Old;
        protected override string[] BossPaths => new[] { "Boss Scene/Lace Boss1" };
        
        public static EncounterDefinition Definition => new()
        {
            Name = "Fire Lace",
            Scene = "Bone_East_12",
            Marker = "bot1",
            CustomSpawnPoint = new Vector2(86f, 8f),
            ComponentType = typeof(FireLace),
            SetupBeforeEnter = () =>
            {
                PlayerData.instance.defeatedLace1 = false;
                PlayerData.instance.encounteredLace1 = true;
                PlayerData.instance.encounteredLace1Grotto = false;
                PlayerData.instance.encounteredLaceBlastedBridge = false;
            },
            TeardownAfterExit = () =>
            {
                PlayerData.instance.defeatedLace1 = true;
            }
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;

        public override void OnPlayerEnter()
        {
            base.OnPlayerEnter();
            BossUtil.ScaleTransitionHP("Boss Scene/Lace Boss1", "Control", BossScaling, "Rage HP");
        }
    }
}
