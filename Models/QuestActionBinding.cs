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
        public bool RunAsConsole { get; set; } = true;

        [XmlArrayItem("Command")]
        public List<string> CommandLines { get; set; }

        public QuestActionBinding()
        {
        }

        public QuestActionBinding(ushort questFlagId, short targetValue, bool runAsConsole, List<string> commandLines)
        {
            QuestFlagId = questFlagId;
            TargetValue = targetValue;
            RunAsConsole = runAsConsole;
            CommandLines = commandLines;
        }
    }
}
