using HutongGames.PlayMaker.Actions;
using UnityEngine;


namespace PantheonOfPharloom
{
    class LastJudgeDeadNotification : BossEncounterCompleteNotification
    {
        void Start()
        {
            var corpse_fsm = GameObjectUtil.FindGameObjectFromScene("Boss Scene/Last Judge/Corpse Last Judge(Clone)")?.LocateMyFSM("Control");
            if (corpse_fsm is null)
            {
                PopLogger.LogError("Could not find last judge corpse fsm");
                return;
            }
            corpse_fsm.GetState("Break 4").InsertMethod(0, BossDead);
            PopLogger.Log("patched last judge");
        }
    }
}