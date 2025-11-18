using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PantheonOfPharloom
{
    // https://github.com/fifty-six/HollowKnight.Vasi/blob/master/Vasi/EnumerableUtil.cs
    [PublicAPI]
    public static class EnumerableUtil
    {
        public static IEnumerable<T> RemoveFirst<T>(this IEnumerable<T> source, Func<T, bool> f)
        {
            using IEnumerator<T> iter = source.GetEnumerator();

            while (iter.MoveNext())
            {
                if (f(iter.Current))
                {
                    // Skip this.

                    break;
                }

                yield return iter.Current;
            }


            while (iter.MoveNext())
                yield return iter.Current;
        }

        public static IEnumerable<T> Append<T>(this IEnumerable<T> source, T elem)
        {
            using IEnumerator<T> iter = source.GetEnumerator();

            while (iter.MoveNext())
                yield return iter.Current;

            yield return elem;
        }

        public static IEnumerable<T> Insert<T>(this IEnumerable<T> source, int index, T elem)
        {
            using IEnumerator<T> iter = source.GetEnumerator();

            int i = 0;

            for (; iter.MoveNext(); i++)
            {
                if (i == index)
                    yield return elem;

                yield return iter.Current;
            }

            if (i == index)
                yield return elem;
        }


        public static Dictionary<TKey, TSource> ToDistinctDictionary<TSource, TKey>(
       this IEnumerable<TSource> source,
       Func<TSource, TKey> keySelector)
        {
            return source
                .GroupBy(keySelector)
                .Select(g => g.First())
                .ToDictionary(keySelector, x => x);
        }

        // Overload with custom equality comparer
        public static Dictionary<TKey, TSource> ToDistinctDictionary<TSource, TKey>(
            this IEnumerable<TSource> source,
            Func<TSource, TKey> keySelector,
            IEqualityComparer<TKey> comparer)
        {
            return source
                .GroupBy(keySelector, comparer)
                .Select(g => g.First())
                .ToDictionary(keySelector, x => x, comparer);
        }

    }
}