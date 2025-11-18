using HutongGames.PlayMaker.Actions;
using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class FourthChorus : BossEncounter
    {
        protected override BossDeathDetectionType BossDeathDetectionType => BossDeathDetectionType.ZeroHp;
        protected override string[] BossPaths => new[] { "Boss Scene/song_golem/Song_Butt/SG_waist/Torso/SG_head" };

        public static EncounterDefinition Definition => new()
        {
            Name = "Fourth Chorus",
            Scene = "Bone_East_08",
            Marker = "right1",
            ComponentType = typeof(FourthChorus)
        };

        public override void ScaleHp()
        {
            base.ScaleHp();

            var phase_control = Bosses[0].gameObject.LocateMyFSM("Phase Control");

            foreach (var state in new[] { "HP Check 1", "HP Check 2", "HP Check 3" })
            {
                var hpCheck = phase_control.GetState(state).GetAction<CompareHP>();
                hpCheck.integer2 = Mathf.CeilToInt(hpCheck.integer2.Value * BossScaling);
            }
        }
        protected override EncounterDefinition EncounterDefinition => Definition;
    }
}
