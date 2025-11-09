using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class LastJudge : BossEncounter
    {
        protected override BossScaling BossScaling => BossScaling.Shining;
        protected override string[] BossPaths => new[] { "Boss Scene/Last Judge" };
        
        public static EncounterDefinition Definition => new()
        {
            Name = "Last Judge",
            Scene = "Coral_Judge_Arena",
            Marker = "left1",
            TransitionDelay = 0.0f,
            CustomSpawnPoint = new Vector2(25f, 25f),
            ComponentType = typeof(LastJudge),
            SetupBeforeEnter = () =>
            {
                GameManager.instance.playerData.bellShrineBellhart = true;
                GameManager.instance.playerData.bellShrineEnclave = true;
                GameManager.instance.playerData.bellShrineGreymoor = true;
                GameManager.instance.playerData.bellShrineShellwood = true;
                GameManager.instance.playerData.bellShrineWilds = true;
                GameManager.instance.playerData.bellShrineBoneForest = true;
                GameManager.instance.playerData.encounteredLastJudge = true;
                GameManager.instance.playerData.defeatedLastJudge = false;

                if (SceneData.instance.persistentBools.scenes.TryGetValue("Coral_Judge_Arena", out var scene_data))
                {
                    if (scene_data.TryGetValue("Last Judge", out var defeatedJudge))
                    {
                        defeatedJudge.Value = false;
                    }
                }
            }
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;

        public override void OnPlayerEnter()
        {
            base.OnPlayerEnter();
            BossUtil.ScaleTransitionHP("Boss Scene/Last Judge", "Control", BossScaling, "HP", "HP P2", "HP P3");
        }

        protected override IEncounterCompletedNotification CreateCompletetionNotifier()
        {
            return gameObject.AddComponent<LastJudgeDeadNotification>();
        }
    }
}
