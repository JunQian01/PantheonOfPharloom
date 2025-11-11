using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class Khann : BossEncounter
    {
        protected override BossDeathDetectionType BossDeathDetectionType => BossDeathDetectionType.ZeroHp;
        
        public static EncounterDefinition Definition => new()
        {
            Name = "Khann",
            Scene = "Memory_Coral_Tower",
            Marker = "door_wakeInMemory",
            CustomSpawnPoint = new Vector2(35f, 360f),
            ComponentType = typeof(Khann)
        };

        protected override EncounterDefinition EncounterDefinition => Definition;

        protected override void TeleportPlayer()
        {
            if (!PantheonOfPharloom.Instance.IgnoreGauntlets.Value)
            {
                base.TeleportPlayer();
                return;
            }

            TeleportPlayerToBoss();
        }
    }
}
