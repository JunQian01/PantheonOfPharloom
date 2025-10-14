using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityExplorer;

namespace  PantheonOfPharloom
{
    public class BossEncounterCompleteNotification : MonoBehaviour, IEncounterCompletedNotification
    {
        public string[] bossPaths;
        public event Action OnEncounterCompleted;

        IEnumerable<HealthManager> FindBossesAutomatic()
        {
            var manual_hm = GameObject.FindObjectsByType<HealthManager>(FindObjectsSortMode.None).OrderByDescending(x => x.hp).GroupBy(x => x.hp).FirstOrDefault();
            if (manual_hm == null)
            {
                ExplorerCore.LogError("Could not automatically find boss, set the boss path.");
                return null;
            }
            return manual_hm;
        }
        public IEnumerable<HealthManager> GetHealthManagers()
        {
            if (bossPaths.Length == 0)
            {
                ExplorerCore.Log("Boss paths were empty, trying to find automatically...");
                return FindBossesAutomatic();
            }
            return bossPaths.GetComponenFromPaths<HealthManager>();
        }

        protected void BossDead()
        {
            ExplorerCore.Log("called BossDead()");
            OnEncounterCompleted?.Invoke();
        }
    }
}