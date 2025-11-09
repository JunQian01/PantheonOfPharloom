using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class FlowerLace : BossEncounter
    {
        protected override BossScaling BossScaling => BossScaling.Shining;
        
        public static EncounterDefinition Definition => new()
        {
            Name = "Flower Lace",
            Scene = "Song_Tower_01",
            Marker = "door_cutsceneEndLaceTower",
            ComponentType = typeof(FlowerLace),
            SetupBeforeEnter = () =>
            {
                PlayerData.instance.encounteredLaceTower = true;
            }
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;

        public override void OnPlayerEnter()
        {
            base.OnPlayerEnter();
            BossUtil.ScaleTransitionHP("Boss Scene/Lace Boss2 New", "Control", BossScaling, "P2 HP", "P3 HP");
            // hacky patch for knight mod
            var fsm = GameObject.Find("Boss Scene/Lace Boss2 New")?.LocateMyFSM("Control");
            if (fsm is not null)
            {
                fsm.SendEvent("BATTLE START REFIGHT");
            }
        }
    }
}
