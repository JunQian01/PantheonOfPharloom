using System;
using System.Linq;
using HutongGames.PlayMaker;
using UnityEngine;
using UnityExplorer;

namespace PantheonOfPharloom
{
    public class BossDeathNotification : BossEncounterCompleteNotification
    {
        
        private int _bossesLeft;

        void Start()
        {
            _bossesLeft = bossPaths.Length;
            foreach (var hm in bossPaths.GetComponenFromPaths<HealthManager>())
            {
                hm.OnDeath += () =>
                {
                    _bossesLeft--;
                    ExplorerCore.Log($"Boss death event received....");
                    if (_bossesLeft == 0)
                    {
                        BossDead();
                    }
                };
                ExplorerCore.Log($"Added received death hook for {hm}");
            }
        }

    }
}