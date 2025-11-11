using HutongGames.PlayMaker.Actions;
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
                PlayerData.instance.collectedWardBossKey = true;
                PlayerData.instance.wardBossEncountered = true;
                PlayerData.instance.visitedWard = true;
            }
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;

        protected override IEncounterCompletedNotification CreateCompletetionNotifier()
        {
            return gameObject.AddComponent<UnravelledDeadNotification>();
        }

        public override void OnPlayerEnter()
        {
            base.OnPlayerEnter();
            if (PantheonOfPharloom.Instance.IgnoreGauntlets.Value)
            {
                var scene_control  = GameObject.Find("Boss Scene")?.LocateMyFSM("Control");
                var setup_state = scene_control?.GetState("P2 Setup");
                setup_state.GetAction<Wait>().time = 0f;
                setup_state.GetAction<WaitBool>().time = 0f;
                scene_control?.SetState("P2 Setup");
            }
        }
    }
}
