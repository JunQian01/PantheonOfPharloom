using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using GlobalSettings;

namespace PantheonOfPharloom
{
    public static class CacheUtils
    {

        private static Stack<Dictionary<string, bool>> BoolStack = new();
        public static void CachePlayerDataBools(params string[] bools)
        {
            var oldValues = new Dictionary<string, bool>();
            foreach (var name in bools)
            {
                oldValues[name] = PlayerData.instance.GetBool(name);
            }
            BoolStack.Push(bools.ToDictionary(x => x, x => PlayerData.instance.GetBool(x)));
        }

        public static void Restore()
        {
            if (BoolStack.Count == 0) return;
            foreach (var (field, val) in BoolStack.Pop())
            {
                PlayerData.instance.SetBool(field, val);
            }
        }
    }
}