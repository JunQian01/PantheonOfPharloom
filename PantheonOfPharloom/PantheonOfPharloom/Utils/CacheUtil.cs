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

    public static class CacheStack<T>
    {
        private static Stack<T> _cache = new();


        public static void Cache(params T[] vals)
        {
            foreach (var val in vals)
                _cache.Push(val);
        }

        public static T Get()
        {
            if (_cache.Count == 0)
            {
                PopLogger.Log("could not restore from cache");
                return default;
            }
            return _cache.Pop();
        }
    }
}