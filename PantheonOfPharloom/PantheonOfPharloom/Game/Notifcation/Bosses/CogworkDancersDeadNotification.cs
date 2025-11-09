using HutongGames.PlayMaker.Actions;
using UnityEngine;


namespace PantheonOfPharloom
{
    class CogworkDancersDeadNotification : BossEncounterCompleteNotification
    {
        void Start()
        {
            var dancer_control = GameObjectUtil.FindGameObjectFromScene("Dancer Control")?.LocateMyFSM("Control");
            if (dancer_control is null)
            {
                PopLogger.LogError("Could not find last judge corpse fsm");
                return;
            }
            dancer_control.GetState("End").InsertMethod(0, BossDead);
            PopLogger.Log("patched cogwork dancers");
        }
    }
}