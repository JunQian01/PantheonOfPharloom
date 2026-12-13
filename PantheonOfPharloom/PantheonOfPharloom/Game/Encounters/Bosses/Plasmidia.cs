using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    /// <summary>
    /// Plasmidia (Sea of Sorrow DLC), optional boss of the Drowned Depths.
    /// Journal record: "Blueblood Angel". Boss object: "Boss Scene/Blue Angel" (1750 HP).
    ///
    /// Bay_Cave_10's "left1" gate is far away at (-0.5, -98), so the hero is placed inside the
    /// arena, within the "Refight Range" trigger. The "Intro Sequence" FSM on "Boss Scene" waits
    /// in "Encountered" for an ENTER trigger before it runs the whole intro and finally hands
    /// control to the boss; a hero teleported into the range does not always produce that trigger
    /// enter, so the event is also sent once the FSM is seen waiting in "Encountered".
    ///
    /// HealthManager.hasSpecialDeath is true, so OnDeath is never raised and the kill is detected
    /// from HP instead. The hold matters here: the angel can cast a heal that refills its HP
    /// shortly after it dropped, which must not count as a kill.
    /// </summary>
    public class Plasmidia : BossEncounter
    {
        protected override string[] BossPaths => ["Boss Scene/Blue Angel"];

        protected override BossDeathDetectionType BossDeathDetectionType => BossDeathDetectionType.ZeroHp;
        protected override float ZeroHpHoldSeconds => 2.0f;

        public static EncounterDefinition Definition => new()
        {
            Name = "Plasmidia",
            Scene = "Bay_Cave_10",
            Marker = "left1",
            CustomSpawnPoint = new Vector2(37f, 14.1f),
            ComponentType = typeof(Plasmidia),
            SetupBeforeEnter = () =>
            {
                CacheUtils.CachePlayerDataBools(
                    "defeatedBlueAngel",
                    "encounteredBlueAngel"
                );
                PlayerData.instance.SetBool("defeatedBlueAngel", false);
                PlayerData.instance.SetBool("encounteredBlueAngel", true);
            },
            TeardownAfterExit = () => CacheUtils.Restore()
        };

        protected override EncounterDefinition EncounterDefinition => Definition;

        public override void OnPlayerEnter()
        {
            base.OnPlayerEnter();

            var fsm = GameObjectUtil.FindGameObjectFromScene("Boss Scene")?.LocateMyFSM("Intro Sequence");
            if (fsm is null)
            {
                PopLogger.LogError("Plasmidia: could not find the \"Intro Sequence\" FSM on \"Boss Scene\"");
                return;
            }

            // ENTER is only handled in "Encountered"; if the range trigger already moved the FSM on,
            // the wait simply times out without sending anything.
            CoroutineUtil.WaitUntilOrTimeout(
                () => fsm != null && fsm.ActiveStateName == "Encountered",
                5f,
                () => fsm.SendEvent("ENTER"));
        }
    }
}
