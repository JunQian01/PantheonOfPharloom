using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


namespace PantheonOfPharloom
{
    public class BossEncounterCompleteNotification : MonoBehaviour, IEncounterCompletedNotification
    {
        public string[] bossPaths;
        public event Action OnEncounterCompleted;

        static IEnumerable<HealthManager> FindBossesAutomatic()
        {
            var manual_hm = GameObject.FindObjectsByType<HealthManager>(FindObjectsSortMode.None).OrderByDescending(x => x.hp).GroupBy(x => x.hp).FirstOrDefault();
            if (manual_hm == null)
            {
                PopLogger.LogError("Could not automatically find boss, set the boss path.");
                return null;
            }
            PopLogger.Log($"Found boss automatically: {string.Join(",", manual_hm.Select(x => x.name))}");
            return manual_hm;
        }
        public static IEnumerable<HealthManager> GetHealthManagers(string[] bossPaths)
        {
            if (bossPaths.Length == 0)
            {
                PopLogger.Log("Boss paths were empty, trying to find automatically...");
                return FindBossesAutomatic();
            }
            return bossPaths.GetComponenFromPaths<HealthManager>();
        }

        protected void BossDead()
        {
            PopLogger.Log("called BossDead()");
            OnEncounterCompleted?.Invoke();
        }
    }
}