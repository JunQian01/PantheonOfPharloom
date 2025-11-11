using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class Groal : BossEncounter
    {
        protected override BossDeathDetectionType BossDeathDetectionType => BossDeathDetectionType.ZeroHp;
        
        public static EncounterDefinition Definition => new()
        {
            Name = "Groal",
            Scene = "Shadow_18",
            Marker = "right1",
            CustomSpawnPoint = new Vector2(55f, 12f),
            ComponentType = typeof(Groal)
        };

        protected override EncounterDefinition EncounterDefinition => Definition;

        public override void OnPlayerEnter()
        {
            base.OnPlayerEnter();
            if (PantheonOfPharloom.Instance.IgnoreGauntlets.Value)
            {
                BossUtil.SkipBossGauntlet(GameObject.Find("Battle Scene")?.gameObject?.GetComponent<BattleScene>());
            }
        }
    }
}
