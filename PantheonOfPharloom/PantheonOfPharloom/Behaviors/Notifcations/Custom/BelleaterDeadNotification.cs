using HutongGames.PlayMaker.Actions;
using UnityEngine;
using UnityExplorer;

namespace PantheonOfPharloom
{
    class BelleaterDeadNotification : BossEncounterCompleteNotification
    {
        void Start()
        {
            var control = GameObjectUtil.FindGameObjectFromScene("Boss Scene/Centipede Control")?.LocateMyFSM("Control");
            if (control is null)
            {
                ExplorerCore.LogError("Could not find cetipede control");
                return;
            }
            control.GetState("Bell Best Appear").InsertMethod(0, BossDead);
            ExplorerCore.Log("Patched bellwater");
        }
    }
}