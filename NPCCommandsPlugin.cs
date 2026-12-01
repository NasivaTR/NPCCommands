using System;
using System.Collections.Generic;
using NPCCommands.Models;
using NPCCommands.Services;
using Rocket.API;
using Rocket.API.Collections;
using Rocket.Core;
using Rocket.Core.Plugins;
using Rocket.Unturned;
using Rocket.Unturned.Player;
using SDG.Unturned;
using Logger = Rocket.Core.Logging.Logger;

namespace NPCCommands
{
    public class NPCCommandsPlugin : RocketPlugin<NPCCommandsConfiguration>
    {
        public static NPCCommandsPlugin Instance { get; private set; }

        internal QuestActionDispatcher Dispatcher { get; } = new QuestActionDispatcher();

        public override TranslationList DefaultTranslations => new TranslationList
        {
            { "npcc_usage", "Usage: /npcc <list | test <player> <flagId> [value] | setflag <player> <flagId> <value> | clearflag <player> <flagId>>" },
            { "npcc_player_not_found", "Online player '{0}' was not found." },
            { "npcc_invalid_flag", "Invalid flag ID '{0}'. Must be between 0 and 65535." },
            { "npcc_invalid_value", "Invalid flag value '{0}'. Must be between -32768 and 32767." },
            { "npcc_list_header", "Loaded quest bindings: {0}" },
            { "npcc_list_empty", "No quest bindings configured." },
            { "npcc_list_item", "#{0} Flag {1}={2} | {3} | cd:{4}s | reset:{5} | perm:{6} | cmds:{7}" },
            { "npcc_test_none", "No bindings matched flag {0}={1} for {2}." },
            { "npcc_test_done", "Simulated flag {0}={1} for {2} ({3} binding(s) evaluated)." },
            { "npcc_setflag_done", "Set flag {0}={1} on {2}." },
            { "npcc_clearflag_done", "Cleared flag {0} from {1}." }
        };

        protected override void Load()
        {
            Instance = this;
            Dispatcher.LoadBindings(Configuration.Instance.QuestBindings);

            PlayerQuests.onAnyFlagChanged += HandleQuestFlagUpdated;
            U.Events.OnPlayerDisconnected += HandlePlayerDisconnected;

            if (!Configuration.Instance.SilentMode)
            {
                Logger.Log($"[NPCCommands] v{Assembly.GetName().Version} active ({Dispatcher.BindingCount} flag bindings).", ConsoleColor.Green);
            }
        }

        protected override void Unload()
        {
            PlayerQuests.onAnyFlagChanged -= HandleQuestFlagUpdated;
            U.Events.OnPlayerDisconnected -= HandlePlayerDisconnected;
            Dispatcher.Clear();
            Instance = null;

            if (!Configuration.Instance.SilentMode)
            {
                Logger.Log("[NPCCommands] Unloaded.", ConsoleColor.Yellow);
            }
        }

        private void HandlePlayerDisconnected(UnturnedPlayer player)
        {
            if (player != null)
            {
                Dispatcher.RemovePlayerCooldowns(player.CSteamID.m_SteamID);
            }
        }

        private void HandleQuestFlagUpdated(PlayerQuests quests, PlayerQuestFlag flag)
        {
            if (quests?.player == null || flag == null)
            {
                return;
            }

            UnturnedPlayer player = UnturnedPlayer.FromPlayer(quests.player);
            if (player == null)
            {
                return;
            }

            ExecuteMatchingBindings(player, flag.id, flag.value);
        }

        internal int ExecuteMatchingBindings(UnturnedPlayer player, ushort flagId, short flagValue)
        {
            List<IndexedBinding> matches = Dispatcher.ResolveMatches(flagId, flagValue);
            if (matches == null || matches.Count == 0)
            {
                return 0;
            }

            ulong rawSteamId = player.CSteamID.m_SteamID;
            string steamId = player.Id;
            string playerName = player.CharacterName;
            bool trace = Configuration.Instance.TraceExecution;
            int executedBindings = 0;

            for (int i = 0; i < matches.Count; i++)
            {
                IndexedBinding indexed = matches[i];
                QuestActionBinding binding = indexed.Rule;

                if (!string.IsNullOrWhiteSpace(binding.RequiredPermission) &&
                    !player.HasPermission(binding.RequiredPermission.Trim()))
                {
                    if (trace)
                    {
                        Logger.Log($"[NPCCommands] Skipped [{flagId}={flagValue}] for {playerName} ({steamId}): missing permission '{binding.RequiredPermission}'.");
                    }
                    continue;
                }

                if (!Dispatcher.TryConsumeCooldown(rawSteamId, indexed.Index, binding.CooldownSeconds))
                {
                    if (trace)
                    {
                        Logger.Log($"[NPCCommands] Skipped [{flagId}={flagValue}] for {playerName} ({steamId}): on cooldown ({binding.CooldownSeconds}s).");
                    }
                    continue;
                }

                executedBindings++;
                IRocketPlayer executor = binding.RunAsConsole ? (IRocketPlayer)new ConsolePlayer() : player;

                foreach (string rawCommand in binding.CommandLines)
                {
                    string command = QuestActionDispatcher.FormatCommandLine(rawCommand, steamId, playerName, flagId, flagValue);
                    if (string.IsNullOrEmpty(command))
                    {
                        continue;
                    }

                    if (trace)
                    {
                        Logger.Log($"[NPCCommands] Dispatching [{flagId}={flagValue}] for {playerName} ({steamId}): {command}");
                    }

                    R.Commands.Execute(executor, command);
                }

                if (binding.ResetFlagAfterTrigger && player.Player?.quests != null)
                {
                    player.Player.quests.sendRemoveFlag(flagId);
                    if (trace)
                    {
                        Logger.Log($"[NPCCommands] Cleared flag {flagId} for {playerName} ({steamId}).");
                    }
                }
            }

            return executedBindings;
        }
    }
}
