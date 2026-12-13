using System;
using System.Linq;
using HutongGames.PlayMaker;
using UnityEngine;


namespace PantheonOfPharloom
{
    public class BossZeroHPNotification : BossEncounterCompleteNotification
    {
        private bool _triggerd = false;

        void Update()
        {
            if (_triggerd) return;
            if (Bosses is null || Bosses.Length == 0) return;

            bool allDead = true;
            foreach (var boss in Bosses)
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
                PopLogger.Log("Bosses reached zero hp....");
                BossDead();
            }
        }
    }
}