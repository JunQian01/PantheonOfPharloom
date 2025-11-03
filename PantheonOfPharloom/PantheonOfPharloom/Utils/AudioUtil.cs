using System.Linq;
using GlobalSettings;
using HutongGames.PlayMaker.Actions;
using UnityEngine;

namespace PantheonOfPharloom
{
    public static class AudioUtil
    {
        public static void PlayUI(this AudioEvent audioEvent, Transform transform)
        {
            audioEvent.SpawnAndPlayOneShot(Audio.DefaultUIAudioSourcePrefab, transform.position);
        }
        public static AudioEvent UIConfirm;

        public static AudioEvent UISimpleToggle;

        public static AudioEvent UICursed;
        public static AudioEvent UIUncursed;

        public static AudioEvent UIChangePane;

        public static AudioEvent UIBarbedBraceletEquip;
        public static AudioEvent UIBarbedBraceletUnequip;

        public static void InitializeClips()
        {
            var all_clips = Resources.FindObjectsOfTypeAll<AudioClip>().Where(x => x.name.ToLower().Contains("ui")).ToDistinctDictionary(x => x.name);
            void CreateAndAssign(string name, ref AudioEvent evnt, float pitchMin = 1f, float pitchMax = 1f, float volume = 1f)
            {
                if (all_clips.TryGetValue(name, out var clip))
                {
                    evnt = AudioEvent.Default;
                    evnt.PitchMin = pitchMin;
                    evnt.PitchMax = pitchMax;
                    evnt.Volume = volume;
                    evnt.Clip = clip;
                }
            }
            CreateAndAssign("ui_button_confirm", ref UIConfirm);
            CreateAndAssign("ui_simple_toggle", ref UISimpleToggle);
            CreateAndAssign("ui_hud_change_cursed_spool", ref UICursed);
            CreateAndAssign("ui_hud_change_cursed_spool", ref UIUncursed, pitchMin: 0.88f, pitchMax: 0.95f);
            CreateAndAssign("ui_change_pane", ref UIChangePane);
            CreateAndAssign("ui_hud_barbed_bracelet_equip", ref UIBarbedBraceletEquip, 0.7f, 0.7f);
            CreateAndAssign("ui_hud_barbed_bracelet_unequip_pt_1", ref UIBarbedBraceletUnequip, 0.6f, 0.6f);
        }
    }
}