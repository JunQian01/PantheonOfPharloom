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

        // Restored through its own handle: the controller sets up the next encounter before it
        // tears down the previous one, which would otherwise pop the wrong snapshot.
        private static CacheUtils.BoolCache _flag_cache;

        public static EncounterDefinition Definition => new()
        {
            Name = "Dreadclaw",
            Scene = "Bay_Cave_11",
            Marker = "left1",
            ComponentType = typeof(Dreadclaw),
            SetupBeforeEnter = () =>
            {
                _flag_cache = CacheUtils.CacheOwnedPlayerDataBools(
                    "defeatedKelpPirateCrew",
                    "encounteredKelpPirateCrew"
                );
                PlayerData.instance.SetBool("defeatedKelpPirateCrew", false);
                PlayerData.instance.SetBool("encounteredKelpPirateCrew", true);
            },
            TeardownAfterExit = () =>
            {
                _flag_cache?.Restore();
                _flag_cache = null;
            }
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
