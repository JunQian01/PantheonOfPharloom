using HutongGames.PlayMaker.Actions;
using UnityEngine;


namespace PantheonOfPharloom
{
    class UnravelledDeadNotification : BossEncounterCompleteNotification
    {
        void Start()
        {
            var control = GameObject.Find("Boss Scene/Conductor Boss")?.LocateMyFSM("Control");
            if (control is null)
            {
                PopLogger.LogError("Could not find control for Unravelled");
                return;
            }
            var death_blow = control.GetState("Death Blow");
            death_blow.InsertMethod(death_blow.Actions.Length - 1, BossDead);
            PopLogger.Log("Patched Unravelled");
        }
    }
}