using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using GlobalSettings;

namespace PantheonOfPharloom
{
    public static class CacheUtils
    {
        private sealed class BoolEntry
        {
            /// <summary>PlayerData the values were read from. A loaded save replaces PlayerData.instance
            /// with a new object, which marks entries of the previous save as stale.</summary>
            public readonly PlayerData Owner;

            public readonly Dictionary<string, bool> Values;

            /// <summary>
            /// Owned entries are only restored through their <see cref="BoolCache"/> handle.
            /// The controller runs the next encounter's SetupBeforeEnter before the previous
            /// encounter's TeardownAfterExit, so with plain push/pop two cached encounters in a row
            /// would restore the wrong (newer) entry.
            /// </summary>
            public readonly bool Owned;

            public BoolEntry(PlayerData owner, Dictionary<string, bool> values, bool owned)
            {
                Owner = owner;
                Values = values;
                Owned = owned;
            }
        }

        private static Stack<BoolEntry> BoolStack = new();

        private static BoolEntry Push(bool owned, params string[] bools)
        {
            var player_data = PlayerData.instance;
            var old_values = new Dictionary<string, bool>();
            foreach (var name in bools)
            {
                old_values[name] = player_data.GetBool(name);
            }
            var entry = new BoolEntry(player_data, old_values, owned);
            BoolStack.Push(entry);
            return entry;
        }

        /// <summary>
        /// Removes entries that were captured from a PlayerData other than the current one.
        /// Their values belong to a save that is no longer loaded and must never be written back.
        /// </summary>
        private static void PruneStale()
        {
            var player_data = PlayerData.instance;
            if (BoolStack.All(entry => ReferenceEquals(entry.Owner, player_data))) return;

            var kept = new List<BoolEntry>(BoolStack.Count);
            while (BoolStack.Count > 0)
            {
                var entry = BoolStack.Pop();
                if (ReferenceEquals(entry.Owner, player_data)) kept.Add(entry);
            }
            kept.Reverse();
            BoolStack = new Stack<BoolEntry>(kept);
        }

        /// <summary>Removes the top-most entry matching <paramref name="match"/>, keeping the order of the rest.</summary>
        private static BoolEntry Take(Func<BoolEntry, bool> match)
        {
            var skipped = new List<BoolEntry>();
            BoolEntry found = null;
            while (BoolStack.Count > 0)
            {
                var entry = BoolStack.Pop();
                if (match(entry))
                {
                    found = entry;
                    break;
                }
                skipped.Add(entry);
            }
            for (var i = skipped.Count - 1; i >= 0; i--)
            {
                BoolStack.Push(skipped[i]);
            }
            return found;
        }

        private static void Apply(BoolEntry entry)
        {
            foreach (var (field, value) in entry.Values)
            {
                PlayerData.instance.SetBool(field, value);
            }
        }

        /// <summary>
        /// Snapshots bools so the next <see cref="Restore"/> puts them back.
        /// Use <see cref="CacheOwnedPlayerDataBools"/> instead when the snapshot is taken and
        /// undone from two different callbacks.
        /// </summary>
        public static void CachePlayerDataBools(params string[] bools) => Push(owned: false, bools);

        /// <summary>
        /// Like <see cref="CachePlayerDataBools"/>, but the returned handle restores exactly this
        /// snapshot, no matter what was pushed or popped in between.
        /// </summary>
        public static BoolCache CacheOwnedPlayerDataBools(params string[] bools) => new(Push(owned: true, bools).Values);

        /// <summary>
        /// Undoes the most recent <see cref="CachePlayerDataBools"/> snapshot.
        /// Snapshots taken through <see cref="CacheOwnedPlayerDataBools"/> are left to their handle.
        /// </summary>
        public static void Restore()
        {
            PruneStale();
            var entry = Take(entry => !entry.Owned);
            if (entry != null)
            {
                Apply(entry);
            }
        }

        /// <summary>
        /// Undoes every snapshot that is still pending, newest first, leaving PlayerData as it was
        /// before the oldest one was taken. Used when a boss rush ends or the hero dies, because
        /// at that point every encounter level snapshot is obsolete as well.
        /// </summary>
        public static void RestoreAll()
        {
            PruneStale();
            while (BoolStack.Count > 0)
            {
                Apply(BoolStack.Pop());
            }
        }

        /// <summary>Handle to one snapshot created by <see cref="CacheOwnedPlayerDataBools"/>.</summary>
        public sealed class BoolCache
        {
            // The snapshot dictionary itself; it also identifies the stack entry by reference.
            private Dictionary<string, bool> _values;

            // Internal on purpose: handles are only meant to be handed out by CacheOwnedPlayerDataBools.
            internal BoolCache(Dictionary<string, bool> values)
            {
                _values = values;
            }

            /// <summary>Restores this snapshot once; later calls and calls after <see cref="RestoreAll"/> do nothing.</summary>
            public void Restore()
            {
                if (_values is null) return;
                var values = _values;
                _values = null;
                PruneStale();
                var entry = Take(candidate => ReferenceEquals(candidate.Values, values));
                if (entry != null)
                {
                    Apply(entry);
                }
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
