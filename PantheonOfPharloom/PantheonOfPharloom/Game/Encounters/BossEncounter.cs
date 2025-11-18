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
            switch (BossDeathDetectionType)
            {
                case BossDeathDetectionType.DeathEvent:
                    {
                        var death_event = gameObject.AddComponent<BossDeathNotification>();
                        death_event.Bosses = _bosses;
                        return death_event;
                    }
                case BossDeathDetectionType.ZeroHp:
                    {
                        var zero_hp = gameObject.AddComponent<BossZeroHPNotification>();
                        zero_hp.Bosses = _bosses;
                        return zero_hp;
                    }
            }

            throw new ArgumentException($"Bad boss dection type {BossDeathDetectionType}");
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