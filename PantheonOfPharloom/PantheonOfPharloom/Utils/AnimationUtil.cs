using System.Collections;
using UnityEngine;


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
            PopLogger.Log("tween done");
        }

        public static IEnumerator Shake(GameObject gameObject, float duration, Vector3 amount)
        {
            iTween.ShakePosition(gameObject, iTween.Hash(
                "amount", amount,
                "time", duration,
                "ignoretimescale", true
            ));
            yield return new WaitForSecondsRealtime(duration);
        }
    }
}