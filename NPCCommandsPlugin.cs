using System;
using NPCCommands.Models;
using NPCCommands.Services;
using Rocket.API;
using Rocket.Core;
using Rocket.Core.Plugins;
using Rocket.Unturned.Player;
using SDG.Unturned;
using Logger = Rocket.Core.Logging.Logger;

namespace NPCCommands
{
    public class NPCCommandsPlugin : RocketPlugin<NPCCommandsConfiguration>
    {
        public static NPCCommandsPlugin Instance { get; private set; }

        private readonly QuestActionDispatcher _dispatcher = new QuestActionDispatcher();

        protected override void Load()
        {
            Instance = this;
            _dispatcher.LoadBindings(Configuration.Instance.QuestBindings);

            PlayerQuests.onAnyFlagChanged += HandleQuestFlagUpdated;

            if (!Configuration.Instance.SilentMode)
            {
                Logger.Log($"[NPCCommands] v{Assembly.GetName().Version} active ({_dispatcher.BindingCount} flag bindings).", ConsoleColor.Green);
            }
        }

        protected override void Unload()
        {
            PlayerQuests.onAnyFlagChanged -= HandleQuestFlagUpdated;
            _dispatcher.Clear();
            Instance = null;

            if (!Configuration.Instance.SilentMode)
            {
                Logger.Log("[NPCCommands] Unloaded.", ConsoleColor.Yellow);
            }
        }

        private void HandleQuestFlagUpdated(PlayerQuests quests, PlayerQuestFlag flag)
        {
            if (quests?.player == null || flag == null)
            {
                return;
            }

            if (!_dispatcher.TryResolve(flag.id, flag.value, out QuestActionBinding[] bindings))
            {
                return;
            }

            UnturnedPlayer player = UnturnedPlayer.FromPlayer(quests.player);
            if (player == null)
            {
                return;
            }

            string steamId = player.Id;
            string playerName = player.CharacterName;
            bool trace = Configuration.Instance.TraceExecution && !Configuration.Instance.SilentMode;

            for (int i = 0; i < bindings.Length; i++)
            {
                QuestActionBinding binding = bindings[i];
                IRocketPlayer executor = binding.RunAsConsole ? (IRocketPlayer)new ConsolePlayer() : player;

                foreach (string rawCommand in binding.CommandLines)
                {
                    string command = QuestActionDispatcher.FormatCommandLine(rawCommand, steamId, playerName, flag.id, flag.value);
                    if (string.IsNullOrEmpty(command))
                    {
                        continue;
                    }

                    if (trace)
                    {
                        Logger.Log($"[NPCCommands] Dispatching [{flag.id}={flag.value}] for {playerName} ({steamId}): {command}");
                    }

                    R.Commands.Execute(executor, command);
                }
            }
        }
    }
}
