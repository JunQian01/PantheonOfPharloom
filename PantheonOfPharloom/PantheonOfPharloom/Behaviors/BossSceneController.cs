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
            gameObject.GetComponent<EventRegister>().ReceivedEvent += () =>
            {
                OnEncounterCompleted?.Invoke();
            };
            ExplorerCore.Log("Added received event hook");
        }
    }
}