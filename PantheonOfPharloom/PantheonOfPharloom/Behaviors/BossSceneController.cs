using System;
using UnityEngine;
using UnityExplorer;

namespace PantheonOfPharloom
{
    public class EncounterController : MonoBehaviour
    {
        public event Action OnEncounterCompleted;
        void Awake()
        {
            var de = gameObject.GetComponent<HealthManager>();

            if (de == null)
            {
                ExplorerCore.LogError("Couild not find enermy death effects on game object");
                return;
            }

            de.OnDeath += () =>
            {
                ExplorerCore.Log("boss died....");
                OnEncounterCompleted?.Invoke();
            };
            ExplorerCore.Log("Added received event hook");
        }
    }
}