using System.Collections.Generic;
using System.Xml.Serialization;
using NPCCommands.Models;
using Rocket.API;

namespace NPCCommands
{
    public class NPCCommandsConfiguration : IRocketPluginConfiguration
    {
        public bool DebugMode { get; set; } = false;
        public bool TraceExecution { get; set; } = false;

        [XmlArrayItem("Binding")]
        public List<QuestActionBinding> QuestBindings { get; set; }

        public void LoadDefaults()
        {
            DebugMode = false;
            TraceExecution = false;
            QuestBindings = new List<QuestActionBinding>
            {
                new QuestActionBinding(
                    questFlagId: 5100,
                    targetValue: 1,
                    runAsConsole: true,
                    commandLines: new List<string>
                    {
                        "say Trader arrival completed by {name}!",
                        "give {steamid} 16"
                    },
                    cooldownSeconds: 5,
                    resetFlagAfterTrigger: true),
                new QuestActionBinding(
                    questFlagId: 5105,
                    targetValue: 2,
                    runAsConsole: false,
                    commandLines: new List<string>
                    {
                        "wallet"
                    })
            };
        }
    }
}
