using HutongGames.PlayMaker.Actions;
using UnityEngine;
using UnityExplorer;

namespace PantheonOfPharloom
{
    class CloverDancersDeadNotification : BossEncounterCompleteNotification
    {
        void Start()
        {
            var corpse_control = GameObjectUtil.FindGameObjectFromScene("Boss Scene/Dancer Control/Dancer A/Corpse Green Prince(Clone)")?.LocateMyFSM("Death");
            if (corpse_control is null)
            {
                ExplorerCore.Log("could not find corpse control for clover dancers");
            }

            var run_fsm = corpse_control.GetState("Heart Death").GetAction<RunFSM>().runFsm;
            var return_state = run_fsm.GetState("Return");
            return_state.RemoveAction<BeginSceneTransition>();
            return_state.AddMethod(BossDead);

        }
    }
}