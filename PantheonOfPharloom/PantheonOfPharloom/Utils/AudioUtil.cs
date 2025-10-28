using System.Linq;
using GlobalSettings;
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
        public static void InitializeClips()
        {
            var all_clips = Resources.FindObjectsOfTypeAll<AudioClip>().Where(x => x.name.ToLower().Contains("ui")).ToDictionary(x => x.name, x => x);
            if (all_clips.TryGetValue("ui_button_confirm", out var ui_confirm))
            {
                UIConfirm = AudioEvent.Default;
                UIConfirm.Clip = ui_confirm;
            }
        }
    }
}