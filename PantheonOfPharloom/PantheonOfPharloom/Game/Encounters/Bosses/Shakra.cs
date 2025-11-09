using System.Collections;
using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class Shakra : BossEncounter
    {
        protected override BossScaling BossScaling => BossScaling.Shining;
        protected override BossDeathDetectionType BossDeathDetectionType => BossDeathDetectionType.ZeroHp;
        
        public static EncounterDefinition Definition => new()
        {
            Name = "Shakra",
            Scene = "Greymoor_08",
            Marker = "left2",
            TransitionDelay = 0.0f,
            ComponentType = typeof(Shakra),
            SetupBeforeEnter = () =>
            {
                PlayerData.instance.mapperMentorConvo = true;
                PlayerData.instance.mapperSparIntro = true;

                var completion = PlayerData.instance.QuestCompletionData.GetData("Shakra Final Quest");
                CacheStack<QuestCompletionData.Completion>.Cache(completion);
                PlayerData.instance.QuestCompletionData.SetData("Shakra Final Quest", QuestCompletionData.Completed);
            },
            TeardownAfterExit = () =>
            {
                var prev_completion = CacheStack<QuestCompletionData.Completion>.Get();
                PlayerData.instance.QuestCompletionData.SetData("Shakra Final Quest", prev_completion);
            }
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;

        public override void OnPlayerEnter()
        {
            base.OnPlayerEnter();
            EventRegister.SendEvent("MAPPER CALL");
            var fsm = GameObjectUtil.FindGameObjectFromScene("Mapper Spar NPC")?.LocateMyFSM("Dialogue");
            if (fsm is null)
            {
                PopLogger.Log("start was null");
                return;
            }
            IEnumerator WaitForState()
            {
                PopLogger.Log("waiting for state....");
                yield return new WaitUntil(() => fsm.ActiveStateName == "Idle");
                yield return new WaitForEndOfFrame();
                fsm.SetState("Start Battle");
            }
            GameManager.instance.StartCoroutine(WaitForState());
        }

        protected override IEncounterCompletedNotification CreateCompletetionNotifier()
        {
            return gameObject.AddComponent<ShakraDeadNotification>();
        }
    }
}
