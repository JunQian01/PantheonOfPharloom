using UnityEngine;


namespace PantheonOfPharloom
{
    class FatherDeadNotification : BossEncounterCompleteNotification
    {
        void Start()
        {
            var fsm = GameObject.Find("Boss Scene/Wisp Pyre Effigy")?.LocateMyFSM("Summon Control");
            if (fsm is null)
            {
                PopLogger.Log("could not find father");
                return;
            }
            fsm.GetState("End").InsertMethod(0, BossDead);
            PopLogger.Log("patched father");
        }
    }
}