using HutongGames.PlayMaker.Actions;
using UnityEngine;
using UnityExplorer;

namespace PantheonOfPharloom
{
    class GrandmotherDeadNotification : BossEncounterCompleteNotification
    {
        void Start()
        {
            // void PatchCinematics(PlayMakerFSM fsm, string name)
            // {
            //     void ResetHornet()
            //     {
            //     }
            //     var state = fsm.GetState(name);
            //     //state.RemoveAction(state.Actions.Length - 1);
            //     state.InsertMethod(state.Actions.Length-1, BossDead);
            //     state.InsertMethod(state.Actions.Length-1, ResetHornet);
            // }
            var normal_death = GameObject.Find("Boss Scene/Death Sequence")?.LocateMyFSM("Control");
            // why is it spelled Contorl....
            var cursed_death = GameObject.Find("Boss Scene/Death Sequence Cursed")?.LocateMyFSM("Contorl");
            if (normal_death is null || cursed_death is null)
            {
                ExplorerCore.LogError("could not find a eath sequence control");
                return;
            }

            normal_death.CreateState("Custom Boss Dead").InsertMethod(0, BossDead);
            var idle = normal_death.GetState("Idle");
            idle.Transitions = [];
            idle.AddTransition("DEATH START", "Custom Boss Dead");
            // PatchCinematics(normal_death, "Death Slashes Up");
            // PatchCinematics(normal_death, "To End Cinematic A");
            // PatchCinematics(normal_death, "To End Cinematic B");
            // PatchCinematics(normal_death, "To End Cinematic C");

            // PatchCinematics(cursed_death, "To Ending D");
            ExplorerCore.Log("patched grandmother silk 3");
        }
    }
}