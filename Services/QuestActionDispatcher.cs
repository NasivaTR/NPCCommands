using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using NPCCommands.Models;

namespace NPCCommands.Services
{
    internal sealed class IndexedBinding
    {
        public int Index { get; }
        public QuestActionBinding Rule { get; }

        public IndexedBinding(int index, QuestActionBinding rule)
        {
            Index = index;
            Rule = rule;
        }
    }

    internal sealed class QuestActionDispatcher
    {
        private readonly List<IndexedBinding> _allBindings = new List<IndexedBinding>();
        private readonly Dictionary<long, IndexedBinding[]> _exactIndex = new Dictionary<long, IndexedBinding[]>();
        private readonly Dictionary<ushort, IndexedBinding[]> _wildcardIndex = new Dictionary<ushort, IndexedBinding[]>();
        private readonly Dictionary<(ulong SteamId, int BindingIndex), long> _cooldowns =
            new Dictionary<(ulong, int), long>();

        public int BindingCount => _allBindings.Count;
        public IReadOnlyList<IndexedBinding> AllBindings => _allBindings;

        public void LoadBindings(IEnumerable<QuestActionBinding> bindings)
        {
            Clear();
            if (bindings == null)
            {
                return;
            }

            var exactBuckets = new Dictionary<long, List<IndexedBinding>>();
            var wildcardBuckets = new Dictionary<ushort, List<IndexedBinding>>();

            int order = 0;
            foreach (QuestActionBinding entry in bindings)
            {
                if (entry?.CommandLines == null || entry.CommandLines.Count == 0)
                {
                    continue;
                }

                var indexed = new IndexedBinding(order++, entry);
                _allBindings.Add(indexed);

                if (entry.MatchAnyValue)
                {
                    if (!wildcardBuckets.TryGetValue(entry.QuestFlagId, out List<IndexedBinding> wList))
                    {
                        wList = new List<IndexedBinding>();
                        wildcardBuckets[entry.QuestFlagId] = wList;
                    }
                    wList.Add(indexed);
                }
                else
                {
                    long key = PackFlagKey(entry.QuestFlagId, entry.TargetValue);
                    if (!exactBuckets.TryGetValue(key, out List<IndexedBinding> eList))
                    {
                        eList = new List<IndexedBinding>();
                        exactBuckets[key] = eList;
                    }
                    eList.Add(indexed);
                }
            }

            foreach (KeyValuePair<long, List<IndexedBinding>> pair in exactBuckets)
            {
                _exactIndex[pair.Key] = pair.Value.ToArray();
            }

            foreach (KeyValuePair<ushort, List<IndexedBinding>> pair in wildcardBuckets)
            {
                _wildcardIndex[pair.Key] = pair.Value.ToArray();
            }
        }

        public void Clear()
        {
            _allBindings.Clear();
            _exactIndex.Clear();
            _wildcardIndex.Clear();
            _cooldowns.Clear();
        }

        public void RemovePlayerCooldowns(ulong steamId)
        {
            if (_cooldowns.Count == 0)
            {
                return;
            }

            List<(ulong, int)> toRemove = null;
            foreach (KeyValuePair<(ulong SteamId, int BindingIndex), long> entry in _cooldowns)
            {
                if (entry.Key.SteamId == steamId)
                {
                    if (toRemove == null)
                    {
                        toRemove = new List<(ulong, int)>();
                    }
                    toRemove.Add(entry.Key);
                }
            }

            if (toRemove == null)
            {
                return;
            }

            for (int i = 0; i < toRemove.Count; i++)
            {
                _cooldowns.Remove(toRemove[i]);
            }
        }

        public List<IndexedBinding> ResolveMatches(ushort flagId, short flagValue)
        {
            _exactIndex.TryGetValue(PackFlagKey(flagId, flagValue), out IndexedBinding[] exact);
            _wildcardIndex.TryGetValue(flagId, out IndexedBinding[] wildcard);

            if (exact == null && wildcard == null)
            {
                return null;
            }

            int capacity = (exact?.Length ?? 0) + (wildcard?.Length ?? 0);
            var matches = new List<IndexedBinding>(capacity);
            if (exact != null)
            {
                matches.AddRange(exact);
            }
            if (wildcard != null)
            {
                matches.AddRange(wildcard);
            }
            return matches;
        }

        public bool TryConsumeCooldown(ulong steamId, int bindingIndex, double cooldownSeconds)
        {
            if (cooldownSeconds <= 0)
            {
                return true;
            }

            long nowTicks = Stopwatch.GetTimestamp();
            var key = (steamId, bindingIndex);
            if (_cooldowns.TryGetValue(key, out long expiresAt) && nowTicks < expiresAt)
            {
                return false;
            }

            long durationTicks = (long)(cooldownSeconds * Stopwatch.Frequency);
            _cooldowns[key] = nowTicks + durationTicks;
            return true;
        }

        public static string FormatCommandLine(
            string template,
            string steamId,
            string playerName,
            ushort flagId,
            short flagValue)
        {
            if (string.IsNullOrWhiteSpace(template))
            {
                return string.Empty;
            }

            string normalized = template.Trim();
            if (normalized.IndexOf('{') < 0)
            {
                return normalized.TrimStart('/');
            }

            string flagText = flagId.ToString();
            string valueText = flagValue.ToString();

            var sb = new StringBuilder(normalized.Length + 24);
            int cursor = 0;
            while (cursor < normalized.Length)
            {
                int open = normalized.IndexOf('{', cursor);
                if (open < 0)
                {
                    sb.Append(normalized, cursor, normalized.Length - cursor);
                    break;
                }

                if (open > cursor)
                {
                    sb.Append(normalized, cursor, open - cursor);
                }

                int close = normalized.IndexOf('}', open + 1);
                if (close < 0)
                {
                    sb.Append(normalized, open, normalized.Length - open);
                    break;
                }

                string token = normalized.Substring(open, close - open + 1);
                string replacement = ResolveToken(token, steamId, playerName, flagText, valueText);
                sb.Append(replacement ?? token);
                cursor = close + 1;
            }

            return sb.ToString().TrimStart('/');
        }

        private static string ResolveToken(string token, string steamId, string playerName, string flagText, string valueText)
        {
            switch (token.ToLowerInvariant())
            {
                case "{steamid}":
                case "{uid}":
                case "{id}":
                    return steamId;
                case "{name}":
                case "{player}":
                case "{character}":
                    return playerName;
                case "{flag}":
                case "{npcflag}":
                    return flagText;
                case "{value}":
                case "{val}":
                    return valueText;
                default:
                    return null;
            }
        }

        private static long PackFlagKey(ushort flagId, short flagValue)
        {
            return ((long)flagId << 16) | (ushort)flagValue;
        }
    }
}
