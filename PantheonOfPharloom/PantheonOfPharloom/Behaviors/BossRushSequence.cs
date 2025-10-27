using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace PantheonOfPharloom
{
    public class BossRushSequence(IEnumerable<Encounter> encounters, Action beforeEncounter = null, Action afterEncounter = null, Action cleanup = null)
    {
        private List<Encounter> _encounters = new(encounters);

        public readonly Action BeforeEncounter = beforeEncounter;
        public readonly Action AfterEncounter = afterEncounter;

        public readonly Action Cleanup = cleanup;

        private int _encounterIndex = -1;

        public bool TryGetNext([MaybeNullWhen(false)] out Encounter next)
        {
            _encounterIndex++;
            if (_encounterIndex == _encounters.Count)
            {
                next = default;
                return false;
            }
            next = _encounters[_encounterIndex];
            return true;
        }

        public bool TryPeekNext([MaybeNullWhen(false)] out Encounter next)
        {
            if (_encounterIndex + 1 >= _encounters.Count)
            {
                next = default;
                return false;
            }
            next = _encounters[_encounterIndex + 1];
            return true;
        }

        public bool IsFirstInSequence => _encounterIndex == 0;
        public Encounter Previous()
        {
            return _encounters[_encounterIndex - 1];
        }

        public Encounter Current()
        {
            Debug.Assert(_encounterIndex >= 0);
            return _encounters[_encounterIndex];
        }
    }
}