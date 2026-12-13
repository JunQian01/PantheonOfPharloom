using System.Collections;
using UnityEngine;


namespace PantheonOfPharloom
{
    public class BossDeathNotification : BossEncounterCompleteNotification
    {
        private int _bossesLeft;

        IEnumerator Start()
        {
            // Additive boss scenes can appear a few frames late; don't latch onto an empty list.
            yield return new WaitUntil(() => Bosses is not null && Bosses.Length > 0);
            _bossesLeft = Bosses.Length;
            foreach (var hm in Bosses)
            {
                hm.OnDeath += () =>
                {
                    _bossesLeft--;
                    PopLogger.Log($"Boss death event received....");
                    if (_bossesLeft == 0)
                    {
                        BossDead();
                    }
                };
                PopLogger.Log($"Added received death hook for {hm}");
            }
        }

    }
}