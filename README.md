# NPCCommands

![Game](https://img.shields.io/badge/Game-Unturned-2ea44f?style=flat-square)
![Framework](https://img.shields.io/badge/Framework-RocketMod%20%2F%20LDM-38bdf8?style=flat-square)
![Category](https://img.shields.io/badge/Category-Automation%20%2F%20NPC%20Plugin-c084fc?style=flat-square)

**Tags:** `Unturned` · `RocketMod Plugin` · `NPC Quest Flags` · `Automation` · `U3DS`

> **Quick Summary:** **NPCCommands** automatically executes configured console or player commands whenever a player's Unturned NPC quest flag changes to a matching `(QuestFlagId, TargetValue)` binding. Supports `{steamid}`, `{name}`, `{flag}`, and `{value}` placeholders with bit-packed O(1) lookup and zero external dependencies. Looking for OpenMod? See **[NPCCommands.OpenMod](https://github.com/NasivaTR/NPCCommands.OpenMod)**.

---

## Download

- Click **[Releases](https://github.com/NasivaTR/NPCCommands/releases/latest)** on GitHub (or open the **[release/](./release)** folder) to download **`NPCCommands-v1.0.0.zip`** (includes `NPCCommands.dll`).

---

## Features

- **Native Quest Flag Hook:** Listens directly to `PlayerQuests.onAnyFlagChanged` without third-party helper modules.
- **Bit-Packed O(1) Dispatch:** Compiles all `(QuestFlagId, TargetValue)` bindings into an indexed lookup table at load time for instant matching.
- **Console or Player Execution:** Runs each binding's command list either as the server console (`RunAsConsole = true`) or on behalf of the triggering player (`RunAsConsole = false`).
- **Dynamic Placeholders:** Expands `{steamid}`, `{name}`, `{flag}`, and `{value}` cleanly in a single pass.
- **Zero-Idle Overhead:** Unhooks all events cleanly on unload and keeps `SilentMode = true` by default.

---

## Installation

1. Download **`NPCCommands-v1.0.0.zip`** from the **[Releases](https://github.com/NasivaTR/NPCCommands/releases/latest)** page (or [`release/`](./release)).
2. Copy **`NPCCommands.dll`** into:
   ```text
   U3DS/Servers/<YourServer>/Rocket/Plugins/NPCCommands.dll
   ```
3. Start your server (or run `/rocket reload`) to generate `Plugins/NPCCommands/NPCCommands.configuration.xml`.
4. Edit `QuestBindings` in `NPCCommands.configuration.xml` and run `/rocket reload`.

---

## Commands & Permissions

This plugin is fully event-driven and registers **no chat commands** and requires **no special permissions** (`RunAsConsole = false` commands still respect the player's normal RocketMod permissions).

---

## Configuration (`NPCCommands.configuration.xml`)

| Option | Default | Description |
| --- | --- | --- |
| `SilentMode` | `true` | Suppresses startup/unload console logs (`true` = silent). |
| `TraceExecution` | `false` | Logs matched flag dispatches to the console when `SilentMode` is `false`. |
| `QuestBindings` | `2 sample bindings` | List of `Binding` entries (`QuestFlagId`, `TargetValue`, `RunAsConsole`, `CommandLines`). |
