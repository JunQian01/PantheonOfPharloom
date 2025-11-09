using System.Collections;
using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class Widow : BossEncounter
    {
        protected override BossScaling BossScaling => BossScaling.Old;
        protected override string[] BossPaths => new[] { "Black Thread States Thread Only Variant/Normal World/Boss Scene/Spinner Boss" };
        
        public static EncounterDefinition Definition => new()
        {
            Name = "Widow",
            Scene = "Belltown_Shrine",
            Marker = "top1",
            TransitionDelay = 0.0f,
            CustomSpawnPoint = new Vector2(49f, 28f),
            ComponentType = typeof(Widow),
            SetupBeforeEnter = () =>
            {
                PlayerData.instance.encounteredSpinner = true;
                PlayerData.instance.bellShrineBellhart = false;
                if (SceneData.instance.persistentInts.scenes.TryGetValue("Belltown_Shrine", out var scene_data))
                {
                    if (scene_data.TryGetValue("Bellshrine Sequence Bellhart", out var state))
                    {
                        state.Value = 0;
                    }
                }
            },
            TeardownAfterExit = () =>
            {
                GameManager.instance.StartCoroutine(RespawnHero());
            }
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;

        private static IEnumerator RespawnHero()
        {
            yield return HeroController.instance.Respawn(HeroController.instance.transform);
        }

        public override void OnPlayerEnter()
        {
            base.OnPlayerEnter();
            var boss_path = "Black Thread States Thread Only Variant/Normal World/Boss Scene/Spinner Boss";

            BossUtil.ScaleTransitionHP(boss_path, "Control", BossScaling, "P2 HP", "P3 HP");
            BossUtil.ScaleTransitionHP(boss_path, "Fake Death", BossScaling, "P3 HP");
        }

        protected override IEncounterCompletedNotification CreateCompletetionNotifier()
        {
            return gameObject.AddComponent<WidowDeadNotification>();
        }
    }
}
