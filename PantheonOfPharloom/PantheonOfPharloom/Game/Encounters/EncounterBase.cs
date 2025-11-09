using System;
using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters
{
    public abstract class EncounterBase : MonoBehaviour, IEncounter
    {
        protected abstract EncounterDefinition EncounterDefinition { get; }
        protected abstract IEncounterCompletedNotification CreateCompletetionNotifier();
        public event Action<EncounterBase> EncounterCompleted;
        
        public IEncounterCompletedNotification SetupCompletionNotification()
        {
            var notifier = CreateCompletetionNotifier();
            if (notifier is null)
            {
                PopLogger.LogError("Failed to create encounter complete notifier");
                return null;
            }
            notifier.OnEncounterCompleted += EncounterComplete;
            return notifier;
        }
        
        public virtual void OnPlayerEnter()
        {
            TeleportPlayer();
        }

        public virtual void OnPlayerExit() {}

        public virtual void SetupBeforeEnter() {}

        public virtual void TeardownAferExit() { }

        protected virtual void TeleportPlayer()
        {
        }

        protected void EncounterComplete()
        {
            EncounterCompleted?.Invoke(this);
        }
    }
}