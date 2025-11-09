using HutongGames.PlayMaker.Actions;
using UnityEngine;


namespace PantheonOfPharloom
{
    class BelleaterDeadNotification : BossEncounterCompleteNotification
    {
        void Start()
        {
            var control = GameObjectUtil.FindGameObjectFromScene("Boss Scene/Centipede Control")?.LocateMyFSM("Control");
            if (control is null)
            {
                PopLogger.LogError("Could not find cetipede control");
                return;
            }
            control.GetState("Bell Best Appear").InsertMethod(0, BossDead);
            PopLogger.Log("Patched bellwater");
        }
    }
}