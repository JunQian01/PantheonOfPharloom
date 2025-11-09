using System;
using System.Collections.Generic;
using HutongGames.PlayMaker.Actions;
using UnityEngine;

namespace PantheonOfPharloom
{
    // OBSOLETE: This registry is no longer used with the new EncounterDefinition architecture.
    // Individual boss classes now handle their own completion notification via CreateCompletetionNotifier().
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

        [Obsolete("This method is obsolete. Use individual boss class CreateCompletetionNotifier() instead.")]
        public static IEncounterCompletedNotification AddEncounterCompletion(GameObject root, string encounterName)
        {
            if (_customNotifications.TryGetValue(encounterName, out var custom_type))
            {
                return root.AddComponent(custom_type) as IEncounterCompletedNotification;
            }
            throw new NotImplementedException("This registry is obsolete. Use EncounterDefinition architecture instead.");
        }
    }
}