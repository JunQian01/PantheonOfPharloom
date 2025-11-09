using InControl;
using PantheonOfPharloom.Attributes;
using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class MossMother1 : BossEncounter
    {
        protected override BossScaling BossScaling => BossScaling.Old;

        protected override string[] BossPaths => [ "Black Thread States/Normal World/Battle Scene/Wave 1/Mossbone Mother" ];
        
        public static EncounterDefinition Definition => new()
        {
            Name = "Moss Mother",
            Scene = "Tut_03",
            Marker = "right1",
            ComponentType = typeof(MossMother1),
            SetupBeforeEnter = () =>
            {
                PlayerData.instance.encounteredMossMother = false;
            },
            TeardownAfterExit = () => {
                PlayerData.instance.encounteredMossMother = true;
            }
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;

        public override void OnPlayerEnter()
        {
            base.OnPlayerEnter();
            GameObjectUtil.FindGameObjectFromScene("Black Thread States/Normal World/Battle Scene/Wave 1")?.gameObject?.SetActive(true);
            PopLogger.Log("Set wave 1 active");
        }

        public override void ScaleHp()
        {
            base.ScaleHp();
            BossUtil.ScaleTransitionHP("Mossbone Mother A", "Control", BossScaling, "HP P2", "HP Call Buddy", "HP Half");
        }
    }
}