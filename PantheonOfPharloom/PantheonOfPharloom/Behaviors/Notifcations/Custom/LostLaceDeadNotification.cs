using UnityEngine;
using UnityExplorer;

namespace PantheonOfPharloom
{

    class LostLaceDeadNotification : BossEncounterCompleteNotification
    {
        void Start()
        {
            var sequence_control = GameObject.Find("Boss Control/Superjump Sequence")?.LocateMyFSM("Control");
            sequence_control.CreateState("Custom Boss Dead").InsertMethod(0, BossDead);
            var crash = sequence_control.GetState("Crash");
            crash.Transitions = [];
            crash.AddTransition("FINISHED", "Custom Boss Dead");
            ExplorerCore.Log("patched lost lace");
        }
    }
}