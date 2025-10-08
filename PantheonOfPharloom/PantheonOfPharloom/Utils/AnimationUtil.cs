using System.Collections;
using UnityEngine;
using UnityExplorer;

namespace PantheonOfPharloom
{
    public static class AnimationUtil
    {
        public static IEnumerator TweenHorizontal(GameObject old, GameObject current, bool toRight, float time, float offsetPos, Vector3? center_pos = null)
        {
            center_pos ??= Vector3.zero;

            yield return null;

            offsetPos *= toRight ? -1f : 1f;
            
            iTween.MoveTo(old, iTween.Hash("position", new Vector3(offsetPos, 0f, 0f), "time", time, "islocal", true, "easetype", iTween.EaseType.easeOutSine, "ignoretimescale", true));

            current.transform.localPosition = new Vector3(-offsetPos, 0f, 0f);
            iTween.MoveTo(current, iTween.Hash("position", center_pos, "time", time, "islocal", true, "easetype", iTween.EaseType.easeOutSine, "ignoretimescale", true));

            yield return new WaitForSecondsRealtime(time);
            old.transform.localPosition = center_pos.Value;
            ExplorerCore.Log("tween done");
        }
    }
}