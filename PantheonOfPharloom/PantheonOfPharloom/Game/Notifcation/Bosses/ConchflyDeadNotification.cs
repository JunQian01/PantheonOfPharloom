using UnityEngine;


namespace PantheonOfPharloom
{
    class ConchflyDeadNotification : BossEncounterCompleteNotification
    {
        void Start()
        {
            var control = GameObject.Find("Boss Scene")?.LocateMyFSM("Control");
            if (control is null)
            {
                PopLogger.Log("Could not find control for conchfly boss scene");
                return;
            }
            control.GetState("Battle End S").InsertMethod(0, BossDead);
            control.GetState("Battle End").InsertMethod(0, BossDead);
            PopLogger.Log("Patch conchflies");
        }
    }
}