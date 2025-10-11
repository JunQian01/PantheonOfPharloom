using System;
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

        void Awake()
        {
            var hm = gameObject.GetComponent<HealthManager>();

            if (hm == null)
            {
                ExplorerCore.LogError($"could not find health manager for {gameObject}");
                return;
            }

            hm.OnDeath += () =>
            {
                ExplorerCore.Log("boss death event received....");
                OnEncounterCompleted?.Invoke();
            };
            ExplorerCore.Log("Added received event hook");
        }
    }

    public class NotifyFromZeroHp : MonoBehaviour, IEncounterCompletedNotification
    {
        public event Action OnEncounterCompleted;

        private HealthManager _hp;

        private bool _triggerd = false;
        void Awake()
        {
            _hp = gameObject.GetComponent<HealthManager>();
            if (_hp == null)
            {
                ExplorerCore.LogError($"could not find health manager for {gameObject}");
                return;
            }
        }

        void Update()
        {
            if (_hp.hp <= 0 && !_triggerd)
            {
                ExplorerCore.Log("Zero hp detected triggering encounter completed...");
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