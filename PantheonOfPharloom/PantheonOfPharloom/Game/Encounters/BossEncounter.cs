using System;
using System.Linq;
using PantheonOfPharloom.Utils;
using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters
{
    public enum BossDeathDetectionType
    {
        DeathEvent,
        ZeroHp,
    }


    public abstract class BossEncounter : EncounterBase
    {
        protected virtual string[] BossPaths => [];
        protected virtual BossDeathDetectionType BossDeathDetectionType => BossDeathDetectionType.DeathEvent;

        /// <summary>
        /// Only used with <see cref="BossDeathDetectionType.ZeroHp"/>: how long every boss has to stay
        /// at 0 HP before the kill counts. Bosses whose HealthManager has hasSpecialDeath never raise
        /// OnDeath, and some of them refill their HP right after hitting zero (revive / heal bubble),
        /// so they need a short hold to avoid counting a non-final 0 HP as a kill. 0 = fire instantly.
        /// </summary>
        protected virtual float ZeroHpHoldSeconds => 0f;

        private HealthManager[] _bosses;

        public HealthManager[] Bosses => _bosses;

        protected float BossScaling => BossConfig.GetScalingData(EncounterDefinition.Name);
        public override void OnPlayerEnter()
        {
            _bosses = [.. BossUtil.FindBossesFromPaths(BossPaths)];
            base.OnPlayerEnter();
            ScaleHp();
            // Disable transition points to prevent early exits
            if (TransitionPoint.TransitionPoints is not null)
            {
                foreach (var point in TransitionPoint.TransitionPoints)
                {
                    if (point is null) continue;
                    // To prevent lace's weird platform from being activated
                    if (point.name.Contains("door")) continue;
                    point.activated = false;
                    if (point.collider is not null)
                    {
                        point.collider.isTrigger = false;
                    }
                    PopLogger.Log($"patched transition: {point}");
                }
            }
        }

        protected void TeleportPlayerToBoss()
        {
            if (_bosses.Length > 0)
            {
                var ground = HeroController.instance.FindGroundPoint(_bosses[0].transform.position, true);
                HeroUtil.TeleportPlayerToCustomSpawn(ground);
            }
            else
            {
                PopLogger.LogError("Could not find boss to teleport to, set custom spawn point");
            }
        }
        protected override void TeleportPlayer()
        {
            if (EncounterDefinition.CustomSpawnPoint.HasValue)
            {
                HeroUtil.TeleportPlayerToCustomSpawn(EncounterDefinition.CustomSpawnPoint.Value);
                return;
            }
            TeleportPlayerToBoss();
        }
        // find teleport point using bosses
        protected override IEncounterCompletedNotification CreateCompletetionNotifier()
        {
            BossEncounterCompleteNotification notifier;
            switch (BossDeathDetectionType)
            {
                case BossDeathDetectionType.DeathEvent:
                    notifier = gameObject.AddComponent<BossDeathNotification>();
                    break;
                case BossDeathDetectionType.ZeroHp:
                    notifier = gameObject.AddComponent<BossZeroHPNotification>();
                    ((BossZeroHPNotification)notifier).HoldSeconds = ZeroHpHoldSeconds;
                    break;
                default:
                    throw new ArgumentException($"Bad boss dection type {BossDeathDetectionType}");
            }
            notifier.Bosses = _bosses;

            // Some rooms (e.g. the Sea of Sorrow DLC boss overlays) finish loading a few
            // frames after OnFinishedEnteringScene. Retry the lookup so the death notifier
            // gets a real boss list instead of an empty one, which would never complete.
            if (_bosses.Length == 0 && BossPaths.Length > 0)
            {
                PopLogger.Log($"Boss not present yet in {EncounterDefinition.Scene}, waiting for it to load...");
                CoroutineUtil.WaitUntilOrTimeout(
                    () => BossUtil.FindBossesFromPaths(BossPaths).Any(),
                    5f,
                    () =>
                    {
                        _bosses = [.. BossUtil.FindBossesFromPaths(BossPaths)];
                        if (_bosses.Length == 0) return;
                        ScaleHp();
                        notifier.Bosses = _bosses;
                    },
                    pollInterval: 0.25f);
            }
            return notifier;
        }

        public virtual void ScaleHp()
        {
            foreach (var boss in _bosses)
            {
                BossUtil.ScaleBossHP(boss, BossScaling);
            }
        }
    }
}