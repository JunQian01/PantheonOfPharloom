using System.Collections;
using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class Phantom : BossEncounter
    {
        protected override BossScaling BossScaling => BossScaling.Shining;
        protected override string[] BossPaths => new[] { "Boss Scene/Phantom" };
        
        public static EncounterDefinition Definition => new()
        {
            Name = "Phantom",
            Scene = "Organ_01",
            Marker = "left1",
            TransitionDelay = 0.0f,
            ComponentType = typeof(Phantom),
            SetupBeforeEnter = () =>
            {
                PlayerData.instance.encounteredPhantom = true;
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

        public override void OnPlayerExit()
        {
            base.OnPlayerExit();
            PopLogger.Log("repatched time scale");
            // need this to fix slow
        }

        protected override IEncounterCompletedNotification CreateCompletetionNotifier()
        {
            return gameObject.AddComponent<PhantomDeadNotification>();
        }
    }
}
