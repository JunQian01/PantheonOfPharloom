using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class Voltvyrm : BossEncounter
    {
        protected override BossScaling BossScaling => BossScaling.Hivesteel;
        protected override BossDeathDetectionType BossDeathDetectionType => BossDeathDetectionType.ZeroHp;
        
        public static EncounterDefinition Definition => new()
        {
            Name = "Voltvyrm",
            Scene = "Coral_29",
            Marker = "left1",
            ComponentType = typeof(Voltvyrm)
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;
    }
}
