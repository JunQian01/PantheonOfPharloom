using UnityEngine;


namespace PantheonOfPharloom
{
    public class BossZeroHPNotification : BossEncounterCompleteNotification
    {
        /// <summary>
        /// Bosses have to stay at 0 HP for this many (unscaled) seconds before the kill counts.
        /// If HP climbs back above zero in the meantime (revive, heal bubble, out-of-bounds save)
        /// the timer resets. 0 completes on the first frame at 0 HP, which is the legacy behaviour.
        /// </summary>
        public float HoldSeconds;

        private bool _triggerd = false;
        private float _atZeroFor;

        void Update()
        {
            if (_triggerd) return;
            if (Bosses is null || Bosses.Length == 0) return;

            bool allDead = true;
            foreach (var boss in Bosses)
            {
                // A boss that was destroyed during its death sequence counts as dead;
                // touching its fields would throw instead.
                if (boss != null && boss.hp > 0)
                {
                    allDead = false;
                    break;
                }

            }

            if (!allDead)
            {
                _atZeroFor = 0f;
                return;
            }

            if (HoldSeconds > 0f)
            {
                _atZeroFor += Time.unscaledDeltaTime;
                if (_atZeroFor < HoldSeconds) return;
            }

            _triggerd = true;
            PopLogger.Log($"Bosses reached zero hp (held for {_atZeroFor:0.00}s)....");
            BossDead();
        }
    }
}
