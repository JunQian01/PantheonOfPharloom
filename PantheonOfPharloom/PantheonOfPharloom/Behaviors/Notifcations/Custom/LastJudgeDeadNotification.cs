using HutongGames.PlayMaker.Actions;
using UnityEngine;
using UnityExplorer;

namespace PantheonOfPharloom
{
    class LastJudgeDeadNotification : BossEncounterCompleteNotification
    {
        void Start()
        {
            var corpse_fsm = GameObjectUtil.FindGameObjectFromScene("Boss Scene/Last Judge/Corpse Last Judge(Clone)")?.LocateMyFSM("Control");
            if (corpse_fsm is null)
            {
                ExplorerCore.LogError("Could not find last judge corpse fsm");
                return;
            }
            corpse_fsm.GetState("Break 4").InsertMethod(0, BossDead);
            ExplorerCore.Log("patched last judge");
        }
    }
}