using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    /// <summary>
    /// Plasmalax (Sea of Sorrow DLC), beneath Gamorga's laboratory.
    /// Journal record: "Blueblood Whale".
    /// Only the head has a HealthManager: "Boss Scene/Blue Whale Boss/Sorting Group/Head" (950 HP).
    ///
    /// "Bay_Island_Basement_boss" is an additive overlay scene, not a room. The room is
    /// "Bay_Island_Basement"; its "Boss Scene Loader" (SceneAdditiveLoadConditional) adds the
    /// overlay when BaySubmersibleDidFirstTravel is false. The overlay's "Boss Scene" control FSM
    /// waits in "Idle" for the hero to enter its "Start Range" trigger (x 272-354), then sends
    /// "BOSS START" to the whale - the spawn point below lies inside that range, so the fight
    /// starts on its own once the hero is placed there.
    ///
    /// HealthManager.hasSpecialDeath is true (ZERO HP leads to Death Hit / Death Steam /
    /// Death Explode / Dead and never raises OnDeath), so the kill is detected from HP.
    /// </summary>
    public class Plasmalax : BossEncounter
    {
        protected override string[] BossPaths => ["Boss Scene/Blue Whale Boss/Sorting Group/Head"];

        protected override BossDeathDetectionType BossDeathDetectionType => BossDeathDetectionType.ZeroHp;
        protected override float ZeroHpHoldSeconds => 2.0f;

        public static EncounterDefinition Definition => new()
        {
            Name = "Plasmalax",
            Scene = "Bay_Island_Basement",
            Marker = "left2",
            // The arena floor is the hard water surface at y ~= 5.4 (Surface Water Region).
            CustomSpawnPoint = new Vector2(295f, 7f),
            ComponentType = typeof(Plasmalax),
            SetupBeforeEnter = () =>
            {
                CacheUtils.CachePlayerDataBools("blueWhale_encountered", "BaySubmersibleDidFirstTravel");
                PlayerData.instance.SetBool("blueWhale_encountered", true);
                // "Boss Scene Loader" test in Bay_Island_Basement.
                PlayerData.instance.SetBool("BaySubmersibleDidFirstTravel", false);
            },
            TeardownAfterExit = () => CacheUtils.Restore()
        };

        protected override EncounterDefinition EncounterDefinition => Definition;
    }
}
