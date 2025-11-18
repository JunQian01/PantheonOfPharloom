using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PantheonOfPharloom
{
    public static class StringUtils
    {
        public static IEnumerable<T> GetComponenFromPaths<T>(this IEnumerable<string> paths)
        {
            foreach (var path in paths)
            {
                var obj = GameObjectUtil.FindGameObjectFromScene(path);
                if (obj is null) continue;
                yield return obj.GetComponent<T>();
            }
        }
    }
}