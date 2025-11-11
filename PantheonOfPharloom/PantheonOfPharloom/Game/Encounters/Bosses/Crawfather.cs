using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class Crawfather : BossEncounter
    {
        public static EncounterDefinition Definition => new()
        {
            Name = "Crawfather",
            Scene = "Room_CrowCourt_02",
            Marker = "top1",
            ComponentType = typeof(Crawfather),
            SetupBeforeEnter = () =>
            {
                PlayerData.instance.encounteredCrowCourt = true;
            }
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
