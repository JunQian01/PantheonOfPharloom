using System;
using System.Linq;
using HutongGames.PlayMaker;
using UnityEngine;
using UnityExplorer;

namespace PantheonOfPharloom
{
     public class BossZeroHPNotification : BossEncounterCompleteNotification
    {
        private HealthManager[] _bosses;

        void Start()
        {
            _bosses = GetHealthManagers().ToArray();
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
                ExplorerCore.Log("Bosses reached zero hp....");
                BossDead();
            }
        }

        void OnDestroy()
        {
            if (!_triggerd)
            {
                ExplorerCore.Log("Gameobject destroy detected triggering encounter completed...");
                _triggerd = true;
                BossDead();
            }
        }
    }
}