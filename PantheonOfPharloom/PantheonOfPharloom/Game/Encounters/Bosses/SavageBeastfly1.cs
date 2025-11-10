
using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class SavageBeastfly1 : BossEncounter
    {
        protected override BossScaling BossScaling => BossScaling.Hivesteel;
        protected override string[] BossPaths => ["Boss Control/Boss Scene/Bone Flyer Giant"];
        public static EncounterDefinition Definition = new()
        {
            Name = "Savage Beastfly",
            Scene = "Ant_19",
            Marker = "left1",
            CustomSpawnPoint = new Vector2(63f, 34.6f),
            ComponentType = typeof(SavageBeastfly1),
        };

        protected override EncounterDefinition EncounterDefinition => Definition;
    }
}