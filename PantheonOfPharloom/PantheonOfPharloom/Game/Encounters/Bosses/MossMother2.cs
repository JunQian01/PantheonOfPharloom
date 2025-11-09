
using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class MossMother2 : BossEncounter
    {
        protected override BossScaling BossScaling => BossScaling.Sharpened;
        
        // Static info for use in sequences without instantiation
        public static EncounterDefinition Definition => new()
        {
            Name = "Moss Mother 2",
            Scene = "Weave_03",
            Marker = "right1",
            CustomSpawnPoint = new Vector2(15f, 21f),
            ComponentType = typeof(MossMother2),
            SetupBeforeEnter = () =>
            {
                if (SceneData.instance.persistentBools.scenes.TryGetValue("Weave_03", out var scene_data))
                {
                    if (scene_data.TryGetValue("Boss Scene", out var defeatedMothers))
                    {
                        defeatedMothers.Value = false;
                    }
                }
            }
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;
        public override void ScaleHp()
        {
            base.ScaleHp();
            BossUtil.ScaleTransitionHP("Mossbone Mother A", "Control", BossScaling, "HP P2", "HP Call Buddy", "HP Half");
        }
    }
}