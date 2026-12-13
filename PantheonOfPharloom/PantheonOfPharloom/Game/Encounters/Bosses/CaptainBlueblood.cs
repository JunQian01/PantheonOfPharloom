using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    /// <summary>
    /// Captain Blueblood (Sea of Sorrow DLC), first fight in Pharloom Bay.
    /// Journal record: "Pirate Boss". Boss object: "Battle Scene/Wave 4/Bay Pirate Boss" (400 HP).
    ///
    /// "Bay_01_boss" is NOT a standalone room - it is an additive overlay scene (15 roots,
    /// no _SceneManager). The playable room is "Bay_01"; its "invasion loader" adds the
    /// overlay only when the PlayerData tests below pass. Loading the overlay directly as
    /// the main scene gives an empty/black room, so we enter Bay_01 and set the flags.
    /// </summary>
    public class CaptainBlueblood : BossEncounter
    {
        protected override string[] BossPaths => ["Battle Scene/Wave 4/Bay Pirate Boss"];

        public static EncounterDefinition Definition => new()
        {
            Name = "Captain Blueblood",
            Scene = "Bay_01",
            Marker = "door1",
            CustomSpawnPoint = new Vector2(131.2f, 9.5f),
            TransitionDelay = 0.0f,
            ComponentType = typeof(CaptainBlueblood),
            SetupBeforeEnter = () =>
            {
                CacheUtils.CachePlayerDataBools(
                    "defeatedBayTownAssault",
                    "bayPirateBossFinalEncountered",
                    "UnlockedBaySubmersible",
                    "completedMemory_seafarer"
                );
                PlayerData.instance.SetBool("defeatedBayTownAssault", false);
                PlayerData.instance.SetBool("bayPirateBossFinalEncountered", false);
                // Bay_01 "invasion loader" tests: defeatedBayTownAssault == false,
                // UnlockedBaySubmersible == true, completedMemory_seafarer == true.
                PlayerData.instance.SetBool("UnlockedBaySubmersible", true);
                PlayerData.instance.SetBool("completedMemory_seafarer", true);
            },
            TeardownAfterExit = () => CacheUtils.Restore()
        };

        protected override EncounterDefinition EncounterDefinition => Definition;

        public override void OnPlayerEnter()
        {
            base.OnPlayerEnter();
            // The additive overlay may finish a few frames later; do both the gauntlet skip
            // and the battle start only once "Battle Scene" exists.
            CoroutineUtil.WaitUntilOrTimeout(
                () => GameObject.Find("Battle Scene") is not null,
                5f,
                () =>
                {
                    var battle_scene = GameObject.Find("Battle Scene")?.GetComponent<BattleScene>();
                    if (BossConfig.IgnoreGauntlets.Value)
                    {
                        BossUtil.SkipBossGauntlet(battle_scene);
                    }
                    // The intro NPC that normally raises this event is skipped in a boss rush.
                    // BattleScene subscribes to "BATTLE START" through battleStartEventRegister.
                    EventRegister.SendEvent("BATTLE START");
                });
        }
    }
}
