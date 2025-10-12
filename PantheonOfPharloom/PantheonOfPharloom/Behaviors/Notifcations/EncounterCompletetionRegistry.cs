using System;
using HutongGames.PlayMaker.Actions;
using UnityEngine;

namespace PantheonOfPharloom
{
    public static class EncounterCompletionRegistry
    {
        public static IEncounterCompletedNotification AddEncounterCompletion(GameObject root, Encounter encounter)
        {
            IEncounterCompletedNotification notification = null;
            if (encounter.SpecialDeath)
            {
                var zero_hp = root.AddComponent<BossZeroHPNotification>();
                zero_hp.bossPaths = encounter.BossPathFromRoot;
                notification = zero_hp;
            }
            else
            {
                var death_event = root.AddComponent<BossDeathNotification>();
                death_event.bossPaths = encounter.BossPathFromRoot;
                notification = death_event;
            }
            return notification;
        }
    }
}