using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class Unravelled : BossEncounter
    {
        public static EncounterDefinition Definition => new()
        {
            Name = "Unravelled",
            Scene = "Ward_02",
            Marker = "right1",
            TransitionDelay = 0.0f,
            ComponentType = typeof(Unravelled),
            SetupBeforeEnter = () =>
            {
                GameManager.instance.playerData.collectedWardBossKey = true;
            }
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;

        protected override IEncounterCompletedNotification CreateCompletetionNotifier()
        {
            return gameObject.AddComponent<UnravelledDeadNotification>();
        }
    }
}
