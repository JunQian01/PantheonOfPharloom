using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


namespace PantheonOfPharloom
{
    public class BossEncounterCompleteNotification : MonoBehaviour, IEncounterCompletedNotification
    {
        public HealthManager[] Bosses;
        public event Action OnEncounterCompleted;

        protected void BossDead()
        {
            PopLogger.Log("called BossDead()");
            OnEncounterCompleted?.Invoke();
        }
    }
}