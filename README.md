# 🗣️ NPCCommands

**Run console or player commands when an NPC quest flag changes.**

![RocketMod](https://img.shields.io/badge/RocketMod-LDM-2563eb?style=for-the-badge) [![Release](https://img.shields.io/github/v/release/NasivaTR/NPCCommands?style=for-the-badge&color=16a34a)](https://github.com/NasivaTR/NPCCommands/releases/latest) [![License](https://img.shields.io/badge/License-MIT-64748b?style=for-the-badge)](https://github.com/NasivaTR/NPCCommands/blob/main/LICENSE)

[**⬇️ Download**](https://github.com/NasivaTR/NPCCommands/releases/latest) · [OpenMod version](https://github.com/NasivaTR/NPCCommands.OpenMod) · [NPC setup guide](https://github.com/NasivaTR/NPCCommands/blob/main/NPC-GUIDE.md)

## ✨ Features

- Match an exact flag value, or any value of a flag.
- Per-player cooldowns, optional permission check and automatic flag reset.
- Run commands as the console or as the player, with placeholders.
- Test bindings in-game with `/npcc`, no cheats needed.

## ⚡ Setup

1. Download the zip from [Releases](https://github.com/NasivaTR/NPCCommands/releases/latest).
2. Copy `NPCCommands.dll` to `U3DS/Servers/<Server>/Rocket/Plugins/`.
3. Restart the server, edit the files in `Plugins/NPCCommands/`, then run `/rocket reload NPCCommands`.

## 🎮 Commands

| Command | Permission | What it does |
| --- | --- | --- |
| `/npcc list` | `npcc` | Lists the loaded bindings. |
| `/npcc test <player> <flagId> [value]` | `npcc` | Simulates a flag change. |
| `/npcc setflag <player> <flagId> <value>` | `npcc` | Sets a quest flag. |
| `/npcc clearflag <player> <flagId>` | `npcc` | Removes a quest flag. |

Permission example:

```xml
<!-- Staff only -->
<Permission Cooldown="0">npcc</Permission>
```

## ⚙️ Configuration

`NPCCommands.configuration.xml`

```xml
<?xml version="1.0" encoding="utf-8"?>
<NPCCommandsConfiguration>
  <!-- Print startup and diagnostic logs -->
  <DebugMode>false</DebugMode>
  <!-- Log every match, skip and command -->
  <TraceExecution>false</TraceExecution>
  <!-- One entry per flag action -->
  <QuestBindings>
    <Binding>
      <QuestFlagId>5100</QuestFlagId>
      <TargetValue>1</TargetValue>
      <MatchAnyValue>false</MatchAnyValue>
      <RunAsConsole>true</RunAsConsole>
      <CooldownSeconds>5</CooldownSeconds>
      <ResetFlagAfterTrigger>true</ResetFlagAfterTrigger>
      <RequiredPermission />
      <CommandLines>
        <Command>say Trader arrival completed by {name}!</Command>
        <Command>give {steamid} 16</Command>
      </CommandLines>
    </Binding>
    <Binding>
      <QuestFlagId>5105</QuestFlagId>
      <TargetValue>2</TargetValue>
      <MatchAnyValue>false</MatchAnyValue>
      <RunAsConsole>false</RunAsConsole>
      <CooldownSeconds>0</CooldownSeconds>
      <ResetFlagAfterTrigger>false</ResetFlagAfterTrigger>
      <RequiredPermission />
      <CommandLines>
        <Command>wallet</Command>
      </CommandLines>
    </Binding>
  </QuestBindings>
</NPCCommandsConfiguration>
```

## 💬 Translations

`NPCCommands.en.translation.xml`

```xml
<?xml version="1.0" encoding="utf-8"?>
<Translations>
  <Translation Id="npcc_usage" Value="Usage: /npcc &lt;list | test &lt;player&gt; &lt;flagId&gt; [value] | setflag &lt;player&gt; &lt;flagId&gt; &lt;value&gt; | clearflag &lt;player&gt; &lt;flagId&gt;&gt;" />
  <Translation Id="npcc_player_not_found" Value="Online player '{0}' was not found." />
  <Translation Id="npcc_invalid_flag" Value="Invalid flag ID '{0}'. Must be between 0 and 65535." />
  <Translation Id="npcc_invalid_value" Value="Invalid flag value '{0}'. Must be between -32768 and 32767." />
  <Translation Id="npcc_list_header" Value="Loaded quest bindings: {0}" />
  <Translation Id="npcc_list_empty" Value="No quest bindings configured." />
  <Translation Id="npcc_list_item" Value="#{0} Flag {1}={2} | {3} | cd:{4}s | reset:{5} | perm:{6} | cmds:{7}" />
  <Translation Id="npcc_test_none" Value="No bindings matched flag {0}={1} for {2}." />
  <Translation Id="npcc_test_done" Value="Simulated flag {0}={1} for {2} ({3} binding(s) evaluated)." />
  <Translation Id="npcc_setflag_done" Value="Set flag {0}={1} on {2}." />
  <Translation Id="npcc_clearflag_done" Value="Cleared flag {0} from {1}." />
</Translations>
```

## 📌 Good to Know

- Placeholders: `{steamid}`, `{name}`, `{flag}`, `{value}`. Use `{steamid}` for player targets, names may contain spaces.
- Nothing happens on click? Set `TraceExecution` to `true` and watch the console.

## 🤝 Support & Contact

Discord: `nasiva` · [Report an issue](https://github.com/NasivaTR/NPCCommands/issues)

MIT licensed, provided "as is" without warranty.
