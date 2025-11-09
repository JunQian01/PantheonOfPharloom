using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class Pinstress : BossEncounter
    {
        protected override BossDeathDetectionType BossDeathDetectionType => BossDeathDetectionType.ZeroHp;
        
        public static EncounterDefinition Definition => new()
        {
            Name = "Pinstress",
            Scene = "Peak_07",
            Marker = "top2",
            TransitionDelay = 2f,
            ComponentType = typeof(Pinstress),
            SetupBeforeEnter = () =>
            {
                PlayerData.instance.QuestCompletionData.SetData("Pinstress Battle", QuestCompletionData.Accepted);
                CacheUtils.CachePlayerDataBools(nameof(PlayerData.instance.blackThreadWorld));
                PlayerData.instance.blackThreadWorld = true;
            },
            TeardownAfterExit = () =>
            {
                PopLogger.Log("called on exit");
                CacheUtils.Restore();
            }
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;

        public override void OnPlayerEnter()
        {
            base.OnPlayerEnter();
            var npc_fsm = GameObjectUtil.FindGameObjectFromScene("Pinstress Control/Pinstress Scene/Pinstress Boss/NPC")?.LocateMyFSM("NPC Control");
            var wake_3 = npc_fsm.GetState("Wake 3");
            wake_3.Transitions = [];
            wake_3.AddTransition("FINISHED", "Battle Start");
        }
    }
}
