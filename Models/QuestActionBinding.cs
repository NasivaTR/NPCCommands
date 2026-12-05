using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace NPCCommands.Models
{
    [Serializable]
    public sealed class QuestActionBinding
    {
        public ushort QuestFlagId { get; set; }
        public short TargetValue { get; set; }
        public bool MatchAnyValue { get; set; } = false;
        public bool RunAsConsole { get; set; } = true;
        public double CooldownSeconds { get; set; } = 0;
        public bool ResetFlagAfterTrigger { get; set; } = false;
        public string RequiredPermission { get; set; } = string.Empty;

        [XmlArrayItem("Command")]
        public List<string> CommandLines { get; set; }

        public QuestActionBinding()
        {
        }

        public QuestActionBinding(
            ushort questFlagId,
            short targetValue,
            bool runAsConsole,
            List<string> commandLines,
            double cooldownSeconds = 0,
            bool resetFlagAfterTrigger = false,
            string requiredPermission = "",
            bool matchAnyValue = false)
        {
            QuestFlagId = questFlagId;
            TargetValue = targetValue;
            MatchAnyValue = matchAnyValue;
            RunAsConsole = runAsConsole;
            CooldownSeconds = cooldownSeconds;
            ResetFlagAfterTrigger = resetFlagAfterTrigger;
            RequiredPermission = requiredPermission ?? string.Empty;
            CommandLines = commandLines;
        }
    }
}
