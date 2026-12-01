using System;
using System.Collections.Generic;
using NPCCommands.Services;
using Rocket.API;
using Rocket.Unturned.Chat;
using Rocket.Unturned.Player;
using SDG.Unturned;
using Steamworks;
using UnityEngine;

namespace NPCCommands.Commands
{
    public class NpccCommand : IRocketCommand
    {
        public AllowedCaller AllowedCaller => AllowedCaller.Both;
        public string Name => "npcc";
        public string Help => "Inspect, test, set, or clear NPC quest flag command bindings.";
        public string Syntax => "<list | test <player> <flagId> [value] | setflag <player> <flagId> <value> | clearflag <player> <flagId>>";
        public List<string> Aliases => new List<string>();
        public List<string> Permissions => new List<string> { "npcc" };

        public void Execute(IRocketPlayer caller, string[] command)
        {
            NPCCommandsPlugin plugin = NPCCommandsPlugin.Instance;
            if (plugin == null)
            {
                return;
            }

            if (command.Length == 0)
            {
                Reply(caller, plugin.Translate("npcc_usage"));
                return;
            }

            string action = command[0].ToLowerInvariant();
            switch (action)
            {
                case "list":
                    HandleList(caller, plugin);
                    return;

                case "test":
                    HandleTest(caller, plugin, command);
                    return;

                case "setflag":
                    HandleSetFlag(caller, plugin, command);
                    return;

                case "clearflag":
                    HandleClearFlag(caller, plugin, command);
                    return;

                default:
                    Reply(caller, plugin.Translate("npcc_usage"));
                    return;
            }
        }

        private static void HandleList(IRocketPlayer caller, NPCCommandsPlugin plugin)
        {
            IReadOnlyList<IndexedBinding> bindings = plugin.Dispatcher.AllBindings;
            if (bindings.Count == 0)
            {
                Reply(caller, plugin.Translate("npcc_list_empty"));
                return;
            }

            Reply(caller, plugin.Translate("npcc_list_header", bindings.Count));
            for (int i = 0; i < bindings.Count; i++)
            {
                var b = bindings[i].Rule;
                string valueText = b.MatchAnyValue ? "*" : b.TargetValue.ToString();
                string mode = b.RunAsConsole ? "console" : "player";
                string perm = string.IsNullOrWhiteSpace(b.RequiredPermission) ? "none" : b.RequiredPermission.Trim();
                Reply(caller, plugin.Translate(
                    "npcc_list_item",
                    i + 1,
                    b.QuestFlagId,
                    valueText,
                    mode,
                    b.CooldownSeconds,
                    b.ResetFlagAfterTrigger,
                    perm,
                    b.CommandLines?.Count ?? 0));
            }
        }

        private static void HandleTest(IRocketPlayer caller, NPCCommandsPlugin plugin, string[] args)
        {
            if (args.Length < 3 || args.Length > 4)
            {
                Reply(caller, plugin.Translate("npcc_usage"));
                return;
            }

            if (!TryResolveTarget(caller, plugin, args[1], out UnturnedPlayer target))
            {
                return;
            }

            if (!ushort.TryParse(args[2], out ushort flagId))
            {
                Reply(caller, plugin.Translate("npcc_invalid_flag", args[2]));
                return;
            }

            short flagValue = 1;
            if (args.Length == 4 && !short.TryParse(args[3], out flagValue))
            {
                Reply(caller, plugin.Translate("npcc_invalid_value", args[3]));
                return;
            }

            int ran = plugin.ExecuteMatchingBindings(target, flagId, flagValue);
            Reply(caller, ran == 0
                ? plugin.Translate("npcc_test_none", flagId, flagValue, target.CharacterName)
                : plugin.Translate("npcc_test_done", flagId, flagValue, target.CharacterName, ran));
        }

        private static void HandleSetFlag(IRocketPlayer caller, NPCCommandsPlugin plugin, string[] args)
        {
            if (args.Length != 4)
            {
                Reply(caller, plugin.Translate("npcc_usage"));
                return;
            }

            if (!TryResolveTarget(caller, plugin, args[1], out UnturnedPlayer target))
            {
                return;
            }

            if (!ushort.TryParse(args[2], out ushort flagId))
            {
                Reply(caller, plugin.Translate("npcc_invalid_flag", args[2]));
                return;
            }

            if (!short.TryParse(args[3], out short flagValue))
            {
                Reply(caller, plugin.Translate("npcc_invalid_value", args[3]));
                return;
            }

            target.Player.quests.sendSetFlag(flagId, flagValue);
            Reply(caller, plugin.Translate("npcc_setflag_done", flagId, flagValue, target.CharacterName));
        }

        private static void HandleClearFlag(IRocketPlayer caller, NPCCommandsPlugin plugin, string[] args)
        {
            if (args.Length != 3)
            {
                Reply(caller, plugin.Translate("npcc_usage"));
                return;
            }

            if (!TryResolveTarget(caller, plugin, args[1], out UnturnedPlayer target))
            {
                return;
            }

            if (!ushort.TryParse(args[2], out ushort flagId))
            {
                Reply(caller, plugin.Translate("npcc_invalid_flag", args[2]));
                return;
            }

            target.Player.quests.sendRemoveFlag(flagId);
            Reply(caller, plugin.Translate("npcc_clearflag_done", flagId, target.CharacterName));
        }

        private static bool TryResolveTarget(IRocketPlayer caller, NPCCommandsPlugin plugin, string query, out UnturnedPlayer target)
        {
            target = null;
            if (ulong.TryParse(query, out ulong steamId) && steamId > 0)
            {
                SteamPlayer sp = PlayerTool.getSteamPlayer(new CSteamID(steamId));
                if (sp != null)
                {
                    target = UnturnedPlayer.FromSteamPlayer(sp);
                }
            }
            else
            {
                target = UnturnedPlayer.FromName(query);
            }

            if (target == null)
            {
                Reply(caller, plugin.Translate("npcc_player_not_found", query));
                return false;
            }

            return true;
        }

        private static void Reply(IRocketPlayer caller, string message)
        {
            if (caller is ConsolePlayer)
            {
                Rocket.Core.Logging.Logger.Log($"[NPCCommands] {message}");
            }
            else
            {
                UnturnedChat.Say(caller, message, Color.cyan);
            }
        }
    }
}
