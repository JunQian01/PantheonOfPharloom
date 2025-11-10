using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Benches
{
    public class Bench : EncounterBase
    {
        public static EncounterDefinition Definition => new()
        {
            Name = "Bench",
            Scene = "Belltown_Room_Spare",
            Marker = "left1",
            TransitionDelay = 0.0f,
            ComponentType = typeof(Bench),
            SetupBeforeEnter = () =>
            {
                PlayerData.instance.BelltownFurnishingDesk = true;
                PlayerData.instance.BelltownFurnishingFairyLights = true;
                PlayerData.instance.BelltownFurnishingGramaphone = true;
                PlayerData.instance.BelltownFurnishingSpa = true;
                PlayerData.instance.BelltownFurnishingSpaAvailable = true;
            }
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;

        protected override IEncounterCompletedNotification CreateCompletetionNotifier()
        {
            PopLogger.Log("Creating Bench Transition Notification");
            return gameObject.AddComponent<BenchTransitionNotification>();
        }
    }
}
