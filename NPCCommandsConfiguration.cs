using System.Collections.Generic;
using System.Xml.Serialization;
using NPCCommands.Models;
using Rocket.API;

namespace NPCCommands
{
    public class NPCCommandsConfiguration : IRocketPluginConfiguration
    {
        public bool SilentMode { get; set; } = true;
        public bool TraceExecution { get; set; } = false;

        [XmlArrayItem("Binding")]
        public List<QuestActionBinding> QuestBindings { get; set; }

        public void LoadDefaults()
        {
            SilentMode = true;
            TraceExecution = false;
            QuestBindings = new List<QuestActionBinding>
            {
                new QuestActionBinding(5100, 1, true, new List<string>
                {
                    "say Trader arrival completed by {name}!",
                    "give {steamid} 16"
                }),
                new QuestActionBinding(5105, 2, false, new List<string>
                {
                    "wallet"
                })
            };
        }
    }
}
