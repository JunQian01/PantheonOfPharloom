using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    /// <summary>
    /// Plasmidia (Sea of Sorrow DLC), optional boss of the Drowned Depths.
    /// Journal record: "Blueblood Angel". Boss object: "Boss Scene/Blue Angel" (1750 HP).
    ///
    /// Bay_Cave_10's "left1" gate is far away at (-0.5, -98), so we spawn inside the
    /// arena (Refight Range). The "Intro Sequence" FSM on "Boss Scene" waits for an
    /// ENTER trigger to run the whole intro and finally send ENTER to the Boss FSM;
    /// without it the boss object stays dormant and never appears.
    /// </summary>
    public class Plasmidia : BossEncounter
    {
        protected override string[] BossPaths => ["Boss Scene/Blue Angel"];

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
            if (fsm is null) return;
            CoroutineUtil.WaitUntilOrTimeout(
                () => fsm.ActiveStateName == "Encountered",
                5f,
                () => fsm.SendEvent("ENTER"));
        }
    }
}
