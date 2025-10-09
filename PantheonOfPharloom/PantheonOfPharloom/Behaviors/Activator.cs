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

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.B))
            {
                //if (BossRushController.Instance.IsActive) return;
                if (!Target.activeInHierarchy)
                {
                    OnActivate(Target);
                }
                else
                {
                    OnDeactivate(Target);
                }
            }
        }
    }
}
