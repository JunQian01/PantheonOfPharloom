using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    /// <summary>
    /// Captain Blueblood (Sea of Sorrow DLC), first fight in Pharloom Bay.
    /// Journal record: "Pirate Boss". Boss object: "Battle Scene/Wave 4/Bay Pirate Boss" (400 HP).
    /// The scene is a multi-wave BattleScene; the boss is the final wave.
    /// </summary>
    public class CaptainBlueblood : BossEncounter
    {
        protected override string[] BossPaths => ["Battle Scene/Wave 4/Bay Pirate Boss"];

        public static EncounterDefinition Definition => new()
        {
            Name = "Captain Blueblood",
            Scene = "Bay_01_boss",
            Marker = "",
            TransitionDelay = 0.0f,
            ComponentType = typeof(CaptainBlueblood),
            SetupBeforeEnter = () =>
            {
                CacheUtils.CachePlayerDataBools(
                    "defeatedBayTownAssault",
                    "bayPirateBossFinalEncountered"
                );
                PlayerData.instance.SetBool("defeatedBayTownAssault", false);
                PlayerData.instance.SetBool("bayPirateBossFinalEncountered", false);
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
