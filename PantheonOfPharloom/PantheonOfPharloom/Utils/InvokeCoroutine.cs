using HutongGames.PlayMaker;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace PantheonOfPharloom
{
    internal class InvokeCoroutine : FsmStateAction
    {
        private readonly Func<IEnumerator> _coro;
        private readonly bool _wait;

        public InvokeCoroutine(Func<IEnumerator> f, bool wait)
        {
            _coro = f;
            _wait = wait;
        }

        private IEnumerator Coroutine()
        {
            yield return _coro.Invoke();
            Finish();
        }

        public override void OnEnter()
        {
            Fsm.Owner.StartCoroutine(_wait ? Coroutine() : _coro.Invoke());

            if (!_wait) Finish();
        }
    }

}
