using System;

namespace PantheonOfPharloom
{
    public interface IEncounterCompletedNotification
    {
        public event Action OnEncounterCompleted;
    };
}