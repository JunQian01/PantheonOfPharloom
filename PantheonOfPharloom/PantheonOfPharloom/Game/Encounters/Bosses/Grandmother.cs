using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class Grandmother : BossEncounter
    {
        protected override BossScaling BossScaling => BossScaling.Shining;
        
        public static EncounterDefinition Definition => new()
        {
            Name = "Grandmother",
            Scene = "Cradle_03",
            Marker = "right2",
            TransitionDelay = 0.0f,
            CustomSpawnPoint = new Vector2(38f, 134f),
            ComponentType = typeof(Grandmother),
            TeardownAfterExit = () =>
            {
                GameCameras.instance.hudCamera.transform.Find("In-game/Anchor TL/Hud Canvas Offset/Hud Canvas").gameObject.LocateMyFSM("Slide Out").SendEvent("IN");
                PlayerData.instance.isInvincible = false;
                PopLogger.Log("did grandmother changes");
            }
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;

        public override void OnPlayerEnter()
        {
            base.OnPlayerEnter();
            BossUtil.ScaleTransitionHP("Silk Boss", "Phase Control", BossScaling,
                "P1 HP",
                "P2 HP",
                "P3 HP",
                "P4 HP",
                "P5 HP",
                "P6 HP");
        }

        public override void OnPlayerExit()
        {
            base.OnPlayerExit();
            HeroController.instance.rb2d.linearVelocity = Vector2.zero;
        }

        protected override IEncounterCompletedNotification CreateCompletetionNotifier()
        {
            return gameObject.AddComponent<GrandmotherDeadNotification>();
        }
    }
}
