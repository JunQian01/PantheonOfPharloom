using HutongGames.PlayMaker.Actions;
using UnityEngine;
using UnityExplorer;

namespace PantheonOfPharloom
{
    class CogworkDancersDeadNotification : BossEncounterCompleteNotification
    {
        void Start()
        {
            var dancer_control = GameObjectUtil.FindGameObjectFromScene("Dancer Control")?.LocateMyFSM("Control");
            if (dancer_control is null)
            {
                ExplorerCore.LogError("Could not find last judge corpse fsm");
                return;
            }
            dancer_control.GetState("End").InsertMethod(0, BossDead);
            ExplorerCore.Log("patched cogwork dancers");
        }
    }
}