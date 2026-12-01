using System;
using System.Collections.Generic;
using System.Text;
using NPCCommands.Models;

namespace NPCCommands.Services
{
    internal sealed class QuestActionDispatcher
    {
        private readonly Dictionary<long, QuestActionBinding[]> _index = new Dictionary<long, QuestActionBinding[]>();

        public int BindingCount => _index.Count;

        public void LoadBindings(IEnumerable<QuestActionBinding> bindings)
        {
            _index.Clear();
            if (bindings == null)
            {
                return;
            }

            var grouped = new Dictionary<long, List<QuestActionBinding>>();
            foreach (QuestActionBinding entry in bindings)
            {
                if (entry?.CommandLines == null || entry.CommandLines.Count == 0)
                {
                    continue;
                }

                long key = PackFlagKey(entry.QuestFlagId, entry.TargetValue);
                if (!grouped.TryGetValue(key, out List<QuestActionBinding> list))
                {
                    list = new List<QuestActionBinding>();
                    grouped[key] = list;
                }

                list.Add(entry);
            }

            foreach (KeyValuePair<long, List<QuestActionBinding>> pair in grouped)
            {
                _index[pair.Key] = pair.Value.ToArray();
            }
        }

        public void Clear() => _index.Clear();

        public bool TryResolve(ushort flagId, short flagValue, out QuestActionBinding[] matched)
        {
            return _index.TryGetValue(PackFlagKey(flagId, flagValue), out matched);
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
                case "{playerid}":
                    return steamId;
                case "{name}":
                case "{playername}":
                    return playerName;
                case "{flag}":
                case "{flagid}":
                    return flagText;
                case "{value}":
                case "{flagvalue}":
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
