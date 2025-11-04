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
    }
}