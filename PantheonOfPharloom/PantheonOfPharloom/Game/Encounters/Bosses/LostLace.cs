using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class LostLace : BossEncounter
    {
        public static EncounterDefinition Definition => new()
        {
            Name = "Lost Lace",
            Scene = "Abyss_Cocoon",
            Marker = "door_entry",
            TransitionDelay = 0.0f,
            ComponentType = typeof(LostLace),
            SetupBeforeEnter = () =>
            {
                PlayerData.instance.EncounteredLostLace = true;
            },
            TeardownAfterExit = () =>
            {
                CoroutineUtil.WaitAndExecute(0.1f, () =>
                {
                    GameObject.Find("Hornet Dummy")?.SetActive(false);
                });
            }
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;

        public override void OnPlayerExit()
        {
            base.OnPlayerExit();
            GameObject.Find("Hornet Dummy")?.SetActive(false);
        }

        protected override IEncounterCompletedNotification CreateCompletetionNotifier()
        {
            return gameObject.AddComponent<LostLaceDeadNotification>();
        }
    }
}
