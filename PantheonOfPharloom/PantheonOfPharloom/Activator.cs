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

        private bool _active = false;

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.B))
            {
                _active = !_active;
                if (_active)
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
