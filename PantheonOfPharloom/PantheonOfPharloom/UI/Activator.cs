using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace PantheonOfPharloom
{
    internal class Activator : MonoBehaviour
    {
        public GameObject Target { get; set; }
        public Action<GameObject> OnActivate { get; set; }
        public Action<GameObject> OnDeactivate { get; set; }


        private bool _activated = false;
        void Update()
        {
            if (PlayerData.instance.isInventoryOpen && !_activated)
            {
                return;
            }
            if (PlayerData.instance.disableInventory || GameManager.instance.isPaused) return;
            if (Input.GetKeyDown(KeyCode.B))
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
