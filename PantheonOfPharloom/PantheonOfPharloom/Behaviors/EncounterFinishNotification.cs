using System;
using HutongGames.PlayMaker;
using UnityEngine;
using UnityExplorer;

namespace PantheonOfPharloom
{
    public interface IEncounterCompletedNotification
    {
        public event Action OnEncounterCompleted;
    };
    
    public class NotifyFromDeathEvent : MonoBehaviour, IEncounterCompletedNotification
    {
        public event Action OnEncounterCompleted;

        [RequiredField]
        public HealthManager[] bosses;

        [RequiredField]
        public int bossesLeft;

        void Start()
        {
            foreach (var hm in bosses)
            {
                hm.OnDeath += () =>
                {
                    bossesLeft--;
                    ExplorerCore.Log($"boss death event received....");
                    if (bossesLeft == 0)
                    {
                        OnEncounterCompleted?.Invoke();
                    }
                };
                ExplorerCore.Log($"Added received event hook for {hm}");
            }
        }

    }

    public class NotifyFromZeroHp : MonoBehaviour, IEncounterCompletedNotification
    {
        public event Action OnEncounterCompleted;

        [RequiredField]
        public HealthManager[] bosses;

        private bool _triggerd = false;

        void Update()
        {
            if (_triggerd) return;

            bool allDead = true;
            foreach (var boss in bosses)
            {
                if (boss.hp > 0)
                {
                    allDead = false;
                    break;
                }
            }

            if (allDead)
            {
                _triggerd = true;
                OnEncounterCompleted?.Invoke();
            }
        }

        void OnDestroy()
        {
            if (!_triggerd)
            {
                ExplorerCore.Log("Gameobject destroy detected triggering encounter completed...");
                _triggerd = true;
                OnEncounterCompleted?.Invoke();
            }
        }
    }
}