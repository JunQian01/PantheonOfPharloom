using System;
using UnityEngine;

namespace PantheonOfPharloom
{
    class BenchTransitionNotification : MonoBehaviour, IEncounterCompletedNotification
    {
        public string nextScene;

        public string nextGate;
        public event Action OnEncounterCompleted;

        void Start()
        {
            var left1 = GameObject.Find("left1");
            var transition_point = left1.GetComponent<TransitionPoint>();
            transition_point.targetScene = nextScene;
            transition_point.entryPoint = nextGate;

            transition_point.OnBeforeTransition += () =>
            {
                OnEncounterCompleted?.Invoke();
            };
        }

    }
}