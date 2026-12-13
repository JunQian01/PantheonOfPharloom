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
        /// The action only runs when the predicate actually becomes true - on timeout nothing
        /// is executed, so a caller can safely assume its preconditions held.
        /// </summary>
        /// <param name="predicate">Checked immediately, then every <paramref name="pollInterval"/> seconds.</param>
        /// <param name="timeout">Unscaled seconds to keep waiting before giving up.</param>
        /// <param name="action">Runs at most once, only on success.</param>
        /// <param name="pollInterval">
        /// Seconds between checks. Pass 0 to check every frame (needed when the caller must
        /// react in the very frame the condition becomes true, e.g. before physics runs).
        /// </param>
        public static void WaitUntilOrTimeout(Func<bool> predicate, float timeout, Action action, float pollInterval = 0.1f)
        {
            IEnumerator Wrapper()
            {
                float elapsed = 0f;
                float since_poll = float.PositiveInfinity; // force an immediate first check
                while (elapsed < timeout)
                {
                    if (since_poll >= pollInterval)
                    {
                        bool met;
                        try
                        {
                            met = predicate();
                        }
                        catch (Exception e)
                        {
                            // A destroyed object mid-wait is just "not ready yet"; keep polling.
                            PopLogger.Log($"[CoroutineUtil] predicate threw ({e.GetType().Name}), keep waiting");
                            met = false;
                        }
                        if (met)
                        {
                            action?.Invoke();
                            yield break;
                        }
                        since_poll = 0f;
                    }
                    float delta = Time.unscaledDeltaTime;
                    since_poll += delta;
                    elapsed += delta;
                    yield return null;
                }
                PopLogger.Log($"[CoroutineUtil] condition not met within {timeout:0.#}s, skipping follow-up action");
            }
            GameManager.instance.StartCoroutine(Wrapper());
        }
    }
}
