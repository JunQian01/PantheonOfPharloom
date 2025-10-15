using HutongGames.PlayMaker.Actions;
using UnityEngine;
using UnityExplorer;

namespace PantheonOfPharloom
{
    class FirstSinnerDeadNotification : BossEncounterCompleteNotification
    {
        void Start()
        {
            var weaver_fsm = GameObjectUtil.FindGameObjectFromScene("Boss Scene/Shrine First Weaver NPC")?.LocateMyFSM("Inspection");
            if (weaver_fsm is null)
            {
                ExplorerCore.LogError("could not finnd first sinner npc");
                return;
            }

            var state = weaver_fsm.GetState("To First Sinner Memory");
            state.Actions = [];
            state.InsertMethod(0, BossDead);
            ExplorerCore.Log("patched weaver fsm");
        }
    }
}