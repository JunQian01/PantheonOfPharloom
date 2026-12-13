using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    /// <summary>
    /// Dreadclaw (Sea of Sorrow DLC), in the Drowned Depths.
    /// Journal record: "Pirate Boss Kelp".
    /// Boss object: "Battle Scene/Wave Final/Bay Pirate Hulk Kelp Variant" (1100 HP).
    /// </summary>
    public class Dreadclaw : BossEncounter
    {
        protected override string[] BossPaths => ["Battle Scene/Wave Final/Bay Pirate Hulk Kelp Variant"];

        public static EncounterDefinition Definition => new()
        {
            Name = "Dreadclaw",
            Scene = "Bay_Cave_11",
            Marker = "left1",
            ComponentType = typeof(Dreadclaw),
            SetupBeforeEnter = () =>
            {
                CacheUtils.CachePlayerDataBools(
                    "defeatedKelpPirateCrew",
                    "encounteredKelpPirateCrew"
                );
                PlayerData.instance.SetBool("defeatedKelpPirateCrew", false);
                PlayerData.instance.SetBool("encounteredKelpPirateCrew", true);
            },
            TeardownAfterExit = () => CacheUtils.Restore()
        };

        protected override EncounterDefinition EncounterDefinition => Definition;

        public override void OnPlayerEnter()
        {
            base.OnPlayerEnter();
            if (BossConfig.IgnoreGauntlets.Value)
            {
                BossUtil.SkipBossGauntlet(GameObject.Find("Battle Scene")?.gameObject?.GetComponent<BattleScene>());
            }
        }
    }
}
