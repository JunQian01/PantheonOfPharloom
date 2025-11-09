using HutongGames.PlayMaker.Actions;
using UnityEngine;


namespace PantheonOfPharloom
{
    class SingleConchflyDeadNotification : BossEncounterCompleteNotification
    {
        void Start()
        {
            var corpse_fsm = GameObjectUtil.FindGameObjectFromScene("Battle Scene/Wave 1/Coral Conch Driller Giant Solo/Corpse Coral Conch Driller Giant Solo(Clone)")?.LocateMyFSM("Death");
            if (corpse_fsm is null)
            {
                PopLogger.LogError("Could not find conch corpse fsm");
                return;
            }
            corpse_fsm.GetState("Stagger").InsertMethod(0, BossDead);
            PopLogger.Log("patched single conchfly");
        }
    }
}