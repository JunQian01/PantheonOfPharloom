using System;
using System.Linq;
using HutongGames.PlayMaker;
using UnityEngine;


namespace PantheonOfPharloom
{
    public class BossDeathNotification : BossEncounterCompleteNotification
    {

        private int _bossesLeft;

        void Start()
        {
            var hms = GetHealthManagers(bossPaths).ToArray();
            _bossesLeft = hms.Length;
            foreach (var hm in hms)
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