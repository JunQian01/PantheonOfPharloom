using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PantheonOfPharloom
{
    public static class StringUtils
    {
        public static string GetLongestCommonPath(params string[] paths)
        {
            if (paths.Length == 1)
            {
                return paths[0];
            }
            if (paths == null || paths.Length == 0)
                return string.Empty;

            var splitPaths = paths
                .Select(p => p.Split('/', StringSplitOptions.RemoveEmptyEntries))
                .ToArray();

            int minLength = splitPaths.Min(p => p.Length);
            int i = 0;

            for (; i < minLength; i++)
            {
                var segment = splitPaths[0][i];
                if (splitPaths.Any(p => p[i] != segment))
                    break;
            }

            if (i == 0)
                return string.Empty;

            return string.Join('/', splitPaths[0], 0, i);
        }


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