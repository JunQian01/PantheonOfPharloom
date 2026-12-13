using System.Collections;
using System.Linq;
using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    /// <summary>
    /// Captain Blueblood (Sea of Sorrow DLC), first fight in Pharloom Bay.
    /// Journal record: "Pirate Boss". Boss object: "Battle Scene/Wave 4/Bay Pirate Boss" (400 HP).
    ///
    /// Layout (verified against the game assembly and assets):
    /// - "Bay_01_boss" is an additive overlay scene, not a room. The room is "Bay_01"; its
    ///   "invasion loader" (SceneAdditiveLoadConditional) adds the overlay when
    ///   defeatedBayTownAssault == false, UnlockedBaySubmersible == true and
    ///   completedMemory_seafarer == true.
    /// - The overlay's BattleScene starts from OnTriggerEnter2D on its own collider, which a
    ///   hero teleported into the room does not trigger reliably. "BATTLE START" is not an event
    ///   BattleScene listens for either - BattleScene *sends* it once the battle begins. So the
    ///   battle is started explicitly through BattleScene.StartBattle().
    /// - In this (first) fight the boss rests in "Leap In Ready" until its "Control" FSM receives
    ///   "BATTLE START", which the story NPC normally sends after a dialogue. The encounter sends
    ///   it directly, and bayPirateBossFinalEncountered = true selects the game's own refight path
    ///   so the NPC never starts its first-meeting dialogue in the middle of the fight.
    /// - HealthManager.hasSpecialDeath is true, so OnDeath is never raised: the kill is detected
    ///   from HP instead, with a hold because an out-of-bounds "Stay Alive" check refills HP.
    /// </summary>
    public class CaptainBlueblood : BossEncounter
    {
        private const string BossControlFsm = "Control";

        // States of the boss "Control" FSM that wait for "BATTLE START":
        // "Leap In Ready" is this fight, "Final Idle" the Treasure Island rematch.
        private static readonly string[] BattleStartWaitStates = ["Leap In Ready", "Final Idle"];

        protected override string[] BossPaths => ["Battle Scene/Wave 4/Bay Pirate Boss"];
        protected override BossDeathDetectionType BossDeathDetectionType => BossDeathDetectionType.ZeroHp;
        protected override float ZeroHpHoldSeconds => 2.0f;

        public static EncounterDefinition Definition => new()
        {
            Name = "Captain Blueblood",
            Scene = "Bay_01",
            // Town gate that opens onto the docks the assault takes place on.
            Marker = "door1",
            // Arrival spot of door1, inside the assault arena.
            CustomSpawnPoint = new Vector2(131.2f, 9.5f),
            TransitionDelay = 2.0f,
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
                PlayerData.instance.SetBool("bayPirateBossFinalEncountered", true);
                PlayerData.instance.SetBool("UnlockedBaySubmersible", true);
                PlayerData.instance.SetBool("completedMemory_seafarer", true);
            },
            TeardownAfterExit = () => CacheUtils.Restore()
        };

        protected override EncounterDefinition EncounterDefinition => Definition;

        public override void OnPlayerEnter()
        {
            base.OnPlayerEnter();

            // Poll every frame: as soon as the overlay appears its BattleScene has to be started
            // here, before its own trigger collider can react to the hero already standing in it.
            CoroutineUtil.WaitUntilOrTimeout(
                () => GameObject.Find("Battle Scene")?.GetComponent<BattleScene>() is not null,
                5f,
                () =>
                {
                    var battle_scene = GameObject.Find("Battle Scene").GetComponent<BattleScene>();
                    if (BossConfig.IgnoreGauntlets.Value)
                    {
                        BossUtil.SkipBossGauntlet(battle_scene);
                    }
                    if (!battle_scene.started)
                    {
                        PopLogger.Log("Starting the pirate assault battle...");
                        battle_scene.StartBattle();
                    }
                    GameManager.instance.StartCoroutine(StartBossIntroWhenReady(battle_scene));
                },
                pollInterval: 0f);
        }

        private IEnumerator StartBossIntroWhenReady(BattleScene battle_scene)
        {
            // With gauntlets kept, the boss wave only becomes active several waves in, so wait
            // for as long as the battle scene exists and the battle has not ended.
            while (battle_scene != null && !battle_scene.completed)
            {
                var boss = Bosses.Length > 0 ? Bosses[0] : null;
                var fsm = boss != null ? boss.gameObject.LocateMyFSM(BossControlFsm) : null;
                if (fsm != null && BattleStartWaitStates.Contains(fsm.ActiveStateName))
                {
                    PopLogger.Log($"Captain is waiting in \"{fsm.ActiveStateName}\", sending BATTLE START");
                    fsm.SendEvent("BATTLE START");
                    yield break;
                }
                yield return null;
            }
        }
    }
}
