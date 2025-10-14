using HutongGames.PlayMaker.Actions;
using UnityEngine;
using UnityExplorer;

namespace PantheonOfPharloom
{
    class PhantomDeadNotification : BossEncounterCompleteNotification
    {
        void Start()
        {
            var phantom_fsm = GameObject.Find("Boss Scene/Phantom")?.LocateMyFSM("Control");
            if (phantom_fsm is null)
            {
                ExplorerCore.LogError("could not finnd phantom");
                return;
            }

            var fade_state = phantom_fsm.GetState("Fade To Black");
            fade_state.GetAction<Wait>().time = 0f;
            var dead_state = phantom_fsm.CreateState("Custom Boss Dead");
            dead_state.InsertMethod(0, BossDead);
            fade_state.Transitions = [];
            fade_state.AddTransition("FINISHED", "Custom Boss Dead");

            ExplorerCore.Log("patched fsm");
        }
    }
}