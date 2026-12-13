using System;
using System.Collections;
using UnityEngine;

namespace PantheonOfPharloom
{
    public static class CoroutineUtil
    {
        public static void WaitAndExecute(float delay, Action action)
        {
            IEnumerator Wrapper()
            {
                yield return new WaitForSeconds(delay);
                action?.Invoke();
            }
            GameManager.instance.StartCoroutine(Wrapper());
        }

        public static void WaitUntilAndExecute(Func<bool> predicate, Action action)
        {
            IEnumerator Wrapper()
            {
                yield return new WaitUntil(predicate);
                action?.Invoke();
            }
            GameManager.instance.StartCoroutine(Wrapper());
        }

        /// <summary>
        /// Like WaitUntilAndExecute but gives up after <paramref name="timeout"/> seconds,
        /// so a bad predicate can never leave a permanent per-frame coroutine behind.
        /// </summary>
        public static void WaitUntilOrTimeout(Func<bool> predicate, float timeout, Action action)
        {
            IEnumerator Wrapper()
            {
                float elapsed = 0f;
                while (elapsed < timeout && !predicate())
                {
                    elapsed += Time.deltaTime;
                    yield return null;
                }
                action?.Invoke();
            }
            GameManager.instance.StartCoroutine(Wrapper());
        }
    }
}