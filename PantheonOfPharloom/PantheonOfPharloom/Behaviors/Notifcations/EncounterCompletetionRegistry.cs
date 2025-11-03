using System;
using System.Collections.Generic;
using HutongGames.PlayMaker.Actions;
using UnityEngine;

namespace PantheonOfPharloom
{
    public static class EncounterCompletionRegistry
    {
        private static readonly Dictionary<string, Type> _customNotifications = new()
        {
            {"Widow", typeof(WidowDeadNotification)},
            {"Phantom", typeof(PhantomDeadNotification)},
            {"Last Judge", typeof(LastJudgeDeadNotification)},
            {"Cogwork Dancers", typeof(CogworkDancersDeadNotification)},
            {"Single Conchfly", typeof(SingleConchflyDeadNotification)},
            {"Double Conchfly", typeof(ConchflyDeadNotification)},
            {"Unravelled", typeof(UnravelledDeadNotification)},
            {"First Sinner", typeof(FirstSinnerDeadNotification)},
            {"Grandmother", typeof(GrandmotherDeadNotification)},
            {"Father of Flame", typeof(FatherDeadNotification)},
            {"Bell Eater", typeof(BelleaterDeadNotification)},
            {"Clover Dancer", typeof(CloverDancersDeadNotification)},
            {"Lost Lace", typeof(LostLaceDeadNotification)},
            {"Bench", typeof(BenchTransitionNotification)},
            {"Shakra", typeof(ShakraDeadNotification)}
        };
        public static IEncounterCompletedNotification AddEncounterCompletion(GameObject root, Encounter encounter)
        {
            IEncounterCompletedNotification notification = null;

            if (_customNotifications.TryGetValue(encounter.Name, out var custom_type))
            {
                return root.AddComponent(custom_type) as IEncounterCompletedNotification;
            }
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