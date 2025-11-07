using System;
using System.Collections.Generic;
using System.Text;
using GlobalEnums;
using InControl;
using UnityEngine;

namespace PantheonOfPharloom
{
    internal class Activator : MonoBehaviour
    {
        public GameObject Target { get; set; }
        public Action<GameObject> OnActivate { get; set; }
        public Action<GameObject> OnDeactivate { get; set; }


        private PlayerAction _action;
        void Start()
        {
            var actions = GameManager.instance.inputHandler.inputActions;
            _action = actions.CreatePlayerAction("Bosses");
            _action.AddDefaultBinding(Key.B);
        }

        private bool _activated = false;

        void Update()
        {
            if (PantheonOfPharloom.ForceDisableUI) return;
            if (PlayerData.instance.isInventoryOpen && !_activated)
            {
                return;
            }
            if (PlayerData.instance.disableInventory || GameManager.instance.isPaused || !GameManager.instance.hasFinishedEnteringScene) return;
            if (GameManager.instance.inputHandler.inputActions.GetPlayerActionByName("Bosses").WasPressed)
            {
                if (!Target.activeInHierarchy)
                {
                    OnActivate(Target);
                    _activated = true;
                }
                else
                {
                    OnDeactivate(Target);
                    _activated = false;
                }
            }
        }
    }
}
