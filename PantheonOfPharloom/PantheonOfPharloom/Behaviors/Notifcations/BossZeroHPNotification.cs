using System;
using System.Linq;
using HutongGames.PlayMaker;
using UnityEngine;


namespace PantheonOfPharloom
{
    public class BossZeroHPNotification : BossEncounterCompleteNotification
    {
        private HealthManager[] _bosses;

        void Start()
        {
            _bosses = GetHealthManagers(bossPaths).ToArray();
        }

        private bool _triggerd = false;


        void Update()
        {
            if (_triggerd) return;

            bool allDead = true;
            foreach (var boss in _bosses)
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