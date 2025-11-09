using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class SignisAndGron : BossEncounter
    {
        protected override BossScaling BossScaling => BossScaling.Hivesteel;
        protected override BossDeathDetectionType BossDeathDetectionType => BossDeathDetectionType.ZeroHp;
        protected override string[] BossPaths => new[] { "Boss Scene/Dock Guard Slasher", "Boss Scene/Dock Guard Thrower" };
        
        public static EncounterDefinition Definition => new()
        {
            Name = "Signis & Gron",
            Scene = "Dock_09",
            Marker = "right1",
            TransitionDelay = 5.0f,
            CustomSpawnPoint = new Vector2(40f, 8f),
            ComponentType = typeof(SignisAndGron)
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;

        public override void OnPlayerEnter()
        {
            base.OnPlayerEnter();
            var boss = GameObjectUtil.FindGameObjectFromScene("Boss Scene/Dock Guard Slasher");
            if (boss is not null)
            {
                BossUtil.ScaleTransitionHP("Boss Scene/Dock Guard Slasher", "Control",
                    BossScaling,
                    "P2 HP",
                    "P3 HP",
                    "P4 HP"
                );
            }
        }
    }
}
