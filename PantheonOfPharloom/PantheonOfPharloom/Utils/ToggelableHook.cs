using System;
using System.Reflection;
using MonoMod.RuntimeDetour;

namespace PantheonOfPharloom
{
    public class ToggleableHook : IDisposable
    {
        private Hook _hook;
        private readonly MethodBase _target;
        private readonly Delegate _detour;
        private bool _enabled;

        public ToggleableHook(MethodBase target, Delegate detour, bool enabled = false)
        {
            _target = target ?? throw new ArgumentNullException(nameof(target));
            _detour = detour ?? throw new ArgumentNullException(nameof(detour));
            _enabled = false;

            if (enabled)
                Enable();
        }

        public void Enable()
        {
            if (_enabled) return;
            _hook = new Hook(_target, _detour);
            _enabled = true;
        }

        public void Disable()
        {
            if (!_enabled) return;
            _hook.Dispose();
            _hook = null;
            _enabled = false;
        }

        public bool IsEnabled => _enabled;

        public void Dispose()
        {
            Disable();
        }
    }
}
