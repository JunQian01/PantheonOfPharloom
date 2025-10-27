using System;
using System.Collections.Generic;
using HarmonyLib;
using MonoMod.RuntimeDetour;

namespace PantheonOfPharloom
{

    public class HeroControllerHooks
    {
        public enum HookBehavior
        {
            DoubleDamage,
            InfiniteDamage
        }

        private static readonly Dictionary<HookBehavior, ToggleableHook> _hooks = [];


        static Action<Action<PlayerData, int, bool, bool>, PlayerData, int, bool, bool> CreateDamageHook(int multiplier, bool absolute)
        {
            return (orig, self, amount, blue, mask) =>
            {
                PopLogger.Log($"calling orig with damage: {multiplier * amount}");
                orig(self, multiplier * amount, blue, !absolute && mask);
            };
        }
        public static void Initialize()
        {
            _hooks[HookBehavior.DoubleDamage] = new ToggleableHook(AccessTools.DeclaredMethod(typeof(PlayerData), nameof(PlayerData.TakeHealth)), CreateDamageHook(2, false));
            _hooks[HookBehavior.InfiniteDamage] = new ToggleableHook(AccessTools.DeclaredMethod(typeof(PlayerData), nameof(PlayerData.TakeHealth)), CreateDamageHook(56, true));
        }

        public static void EnableDoubleDamage()
        {
            PopLogger.Log($"enabling double damage");
            _hooks[HookBehavior.DoubleDamage].Enable();
        }
        public static void DisableDoubleDamage()
        {
            PopLogger.Log($"disabling double damage");
            _hooks[HookBehavior.DoubleDamage].Disable();
        }
        public static void EnableInfiniteDamage()
        {
            _hooks[HookBehavior.InfiniteDamage].Enable();
        }
        public static void DisableInfiniteDamage()
        {
            _hooks[HookBehavior.InfiniteDamage].Disable();
        }
    }
}