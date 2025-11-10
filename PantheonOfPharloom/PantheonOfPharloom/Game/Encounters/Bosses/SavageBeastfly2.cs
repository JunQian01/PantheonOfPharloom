
using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class SavageBeastfly2 : BossEncounter
    {
        protected override BossScaling BossScaling => BossScaling.Hivesteel;
        protected override string[] BossPaths => ["Boss Scene Beastfly/Beastfly States/Active/Bone Flyer Giant"];

        public static EncounterDefinition Definition => new()
        {
            Name = "Savage Beastfly 2",
            Scene = "Bone_East_08",
            Marker = "right1",
            CustomSpawnPoint = new Vector2(82f, 8f),
            ComponentType = typeof(SavageBeastfly2),
            SetupBeforeEnter = () =>
            {
                PlayerData.instance.QuestCompletionData.SetData("Beastfly Hunt", QuestCompletionData.Accepted);
                CacheUtils.CachePlayerDataBools(
                nameof(PlayerData.instance.defeatedBoneFlyerGiantGolemScene),
                nameof(PlayerData.instance.defeatedSongGolem)
                );
                PlayerData.instance.defeatedBoneFlyerGiantGolemScene = false;
                PlayerData.instance.defeatedSongGolem = true;
            },
            TeardownAfterExit = () =>
            {
                CacheUtils.Restore();
            }
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;
    }
}