using HutongGames.PlayMaker.Actions;
using UnityEngine;
using UnityExplorer;

namespace PantheonOfPharloom
{
    class WidowDeadNotification : BossEncounterCompleteNotification
    {
        void Start()
        {
            var widow_fsm = GameObject.Find("Boss Scene/Spinner Boss")?.LocateMyFSM("Control");
            if (widow_fsm is null)
            {
                ExplorerCore.LogError("could not finnd window");
                return;
            }

            var fade_state = widow_fsm.GetState("Fade To Black");
            fade_state.GetAction<Wait>(6).time = 0f;
            widow_fsm.GetState("Fade").GetAction<Wait>().time = 0f;

            var dead_state = widow_fsm.CreateState("Custom Boss Dead");
            dead_state.InsertMethod(0, BossDead);
            fade_state.Transitions = [];
            fade_state.AddTransition("FINISHED", "Custom Boss Dead");
            ExplorerCore.Log("patched fssm");
        }
    }
}