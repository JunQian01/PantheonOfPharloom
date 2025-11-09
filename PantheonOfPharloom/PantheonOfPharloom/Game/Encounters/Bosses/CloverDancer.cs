using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class CloverDancer : BossEncounter
    {
        protected override string[] BossPaths => new[] { "Boss Scene/Dancer Control/Dancer A" };
        
        public static EncounterDefinition Definition => new()
        {
            Name = "Clover Dancer",
            Scene = "Clover_10",
            Marker = "left1",
            TransitionDelay = 0.0f,
            CustomSpawnPoint = new Vector2(93f, 38f),
            ComponentType = typeof(CloverDancer),
            SetupBeforeEnter = () =>
            {
                if (SceneData.instance.persistentBools.scenes.TryGetValue("Clover_10", out var scene_data))
                {
                    if (scene_data.TryGetValue("Dancer A", out var defeatedJudge))
                    {
                        defeatedJudge.Value = false;
                    }
                }
            }
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;

        protected override IEncounterCompletedNotification CreateCompletetionNotifier()
        {
            return gameObject.AddComponent<CloverDancersDeadNotification>();
        }
    }
}
