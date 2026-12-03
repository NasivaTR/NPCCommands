# NPCCommands

![Game](https://img.shields.io/badge/Game-Unturned-2ea44f?style=flat-square)
![Framework](https://img.shields.io/badge/Framework-RocketMod%20%2F%20LDM-38bdf8?style=flat-square)
![Category](https://img.shields.io/badge/Category-Automation%20%2F%20NPC%20Plugin-c084fc?style=flat-square)

**Tags:** `Unturned` · `RocketMod Plugin` · `NPC Quest Flags` · `Automation` · `U3DS`

> **Quick Summary:** **NPCCommands** automatically runs configured server console or player commands whenever a player's Unturned NPC quest flag updates to a matching `(QuestFlagId, TargetValue)` or wildcard binding. Includes per-binding cooldowns against dialogue click-spam, automatic flag cleanup (`sendRemoveFlag`), optional permission gating, and `/npcc` admin testing tools. Looking for OpenMod? See **[NPCCommands.OpenMod](https://github.com/NasivaTR/NPCCommands.OpenMod)**.

---

## Download

- Click **[Releases](https://github.com/NasivaTR/NPCCommands/releases/latest)** on GitHub to download **`NPCCommands-v1.0.0.zip`** (includes `NPCCommands.dll`).

---

## Features

- **Native Quest Flag Hook:** Listens directly to `PlayerQuests.onAnyFlagChanged` with bit-packed O(1) lookup (`((long)flagId << 16) | (ushort)value`) and zero external dependencies.
- **Exact & Wildcard Matching:** Match specific `(QuestFlagId, TargetValue)` pairs or enable `MatchAnyValue` to trigger on every value update for a flag.
- **Spam-Safe Cooldowns:** Per-player `CooldownSeconds` prevents 20 Hz dialogue click-spam from duplicating repeatable NPC rewards.
- **Clean Repeatable Flag Reset:** `ResetFlagAfterTrigger` removes the flag cleanly via `sendRemoveFlag` (without recursively firing flag-change events or needing `Cheats`).
- **Optional Permission Gate:** Enforce `RequiredPermission` on the triggering player before executing commands, even when `RunAsConsole = true`.
- **Admin Testing Without Cheats:** Use `/npcc list`, `/npcc test`, `/npcc setflag`, and `/npcc clearflag` directly on live servers.

---

## Installation

1. Download **`NPCCommands-v1.0.0.zip`** from the **[Releases](https://github.com/NasivaTR/NPCCommands/releases/latest)** page.
2. Copy **`NPCCommands.dll`** into:
   ```text
   U3DS/Servers/<YourServer>/Rocket/Plugins/NPCCommands.dll
   ```
3. Start your server (or run `/rocket reload`) to generate `Plugins/NPCCommands/NPCCommands.configuration.xml` and `NPCCommands.translation.xml`.
4. Add your `QuestBindings` in `NPCCommands.configuration.xml` and run `/rocket reload`.

---

## Commands & Permissions

| Command | Permission | Caller | Description |
| --- | --- | --- | --- |
| `/npcc list` | `npcc` | Both | Lists all loaded quest flag bindings and their settings. |
| `/npcc test <player> <flagId> [value]` | `npcc` | Both | Simulates a flag update for an online player (default `value = 1`). |
| `/npcc setflag <player> <flagId> <value>` | `npcc` | Both | Sets a quest flag on an online player without requiring `Cheats`. |
| `/npcc clearflag <player> <flagId>` | `npcc` | Both | Removes a quest flag cleanly from an online player. |

### Recommended Role Setup (`Permissions.config.xml`)

- **Default Players:** No plugin permission required unless a binding specifies `RequiredPermission` (e.g., grant `vip.npc` to VIP players).
- **Admins / NPC Builders:**
  - Grant `npcc` *(or `*` superadmin)* for `/npcc`.

---

## Configuration (`NPCCommands.configuration.xml`)

| Option | Default | Description |
| --- | --- | --- |
| `SilentMode` | `true` | Suppresses startup/unload console logs (`true` = silent). |
| `TraceExecution` | `false` | Logs binding matches, skips (permission/cooldown), dispatched commands, and flag resets independently of `SilentMode`. |
| `QuestBindings` | `2 sample bindings` | List of `Binding` entries evaluated when a player's flag updates. |

### Binding Entry Fields (`<Binding>`)

| Field | Default | Description |
| --- | --- | --- |
| `QuestFlagId` | — | Unsigned 16-bit NPC quest flag ID (`0`–`65535`). |
| `TargetValue` | `0` | Exact signed 16-bit value (`-32768`–`32767`) to match (`Flag_Bool` sets `True` = `1`, `False` = `0`). |
| `MatchAnyValue` | `false` | When `true`, ignores `TargetValue` and triggers on any value set for `QuestFlagId`. |
| `RunAsConsole` | `true` | `true` runs `CommandLines` as server console; `false` runs them as the triggering player. |
| `CooldownSeconds` | `0` | Minimum seconds per player between triggers of this binding (`0` disables cooldown). |
| `ResetFlagAfterTrigger` | `false` | Automatically removes `QuestFlagId` via `sendRemoveFlag` after commands execute. |
| `RequiredPermission` | `""` | Optional RocketMod permission required on the player before running this binding. |
| `CommandLines` | `[]` | Ordered list of commands to run (`/` prefix is automatically stripped). |

### Placeholders

| Token | Value | Recommended Usage |
| --- | --- | --- |
| `{steamid}` | Player's 64-bit Steam ID | Always use `{steamid}` for player-target arguments (e.g., `give {steamid} 16`, `heal {steamid}`). |
| `{name}` | Player character name | Use inside broadcast/chat text (e.g., `say Welcome {name}!`), as names with spaces break unquoted target args. |
| `{flag}` | Triggered flag ID | Logging or passing the flag ID to another command. |
| `{value}` | New flag value | Progress counters or value-based commands. |

*(Shorthand aliases `{id}` / `{uid}` for `{steamid}`, `{player}` / `{character}` for `{name}`, `{npcflag}` for `{flag}`, and `{val}` for `{value}` also work automatically.)*

---

## Unturned NPC Setup Guide

### How Unturned NPCs Trigger `NPCCommands`

1. A player interacts with an **NPC Character** (`Type NPC`) or **Interactive Object** (`Interactability Dialogue`), opening a **Dialogue** (`Type Dialogue`).
2. Clicking a dialogue response or finishing a quest modifies a player flag via **`Flag_Short`**, **`Flag_Bool`**, **`Flag_Math`**, or **Quest Completion**.
3. Unturned fires `PlayerQuests.onAnyFlagChanged` on the server, and **NPCCommands** immediately matches the flag ID/value and runs your configured commands.

### Important Unturned `.dat` Rules

- **Folder Layout:** Place custom NPC files in your map or server bundle under `Bundles/NPCs/Characters/<Name>/`, `Bundles/NPCs/Dialogues/<Name>/`, and `Bundles/NPCs/Quests/<Name>/`. Each folder contains two files: `Asset.dat` (logic) and `English.dat` (visible text).
- **ID & GUID Requirements:** All custom `ID` values must be **`>= 2000`** (IDs below `2000` are reserved for vanilla assets). Give each asset a unique 32-character hex `GUID` (you can generate one with `guid` tools or let Unturned generate it on first launch).
- **`Flag_Bool` Mapping:** In Unturned, `Reward_#_Type Flag_Bool` with `Value True` sets flag value **`1`**, and `Value False` sets **`0`**.
- **Required `Modification` Key:** When using `Reward_#_Type Flag_Short`, you **must** include `Reward_#_Modification Assign` (or `Increment` / `Decrement`); omitting it does nothing.
- **Avoid Flag Collisions:** Completing an Unturned `Quest` (`ID 2100`) automatically sets flag `2100` to `1`. Keep custom `QuestFlagId` numbers (e.g., `5100+`) separate from your `Quest` IDs unless intentionally triggering on quest turn-in.

---

### Example 1 — One-Time Starter Kit NPC (Console Rewards + Native Lock)

Give new players items and XP once per character using `Flag_Bool` to lock the button after claiming.

**NPC Character — `Bundles/NPCs/Characters/Supply_Officer/Asset.dat`**
```text
GUID a1b2c3d4e5f64789a1b2c3d4e5f60001
Type NPC
ID 2000
Dialogue 2001
Pose STAND
Shirt 234
Pants 235
Hat 239
```

**NPC Localization — `Bundles/NPCs/Characters/Supply_Officer/English.dat`**
```text
Name Supply Officer
Character <color=rare>Supply Officer</color>
```

**NPC Dialogue — `Bundles/NPCs/Dialogues/Supply_Dialogue/Asset.dat`**
```text
GUID a1b2c3d4e5f64789a1b2c3d4e5f60002
Type Dialogue
ID 2001

Messages 2

// Message 0: Shown only before flag 5100 is claimed
Message_0_Pages 1
Message_0_Responses 1
Message_0_Response_0 0
Message_0_Conditions 1
Message_0_Condition_0_Type Flag_Bool
Message_0_Condition_0_ID 5100
Message_0_Condition_0_Value False
Message_0_Condition_0_Allow_Unset

// Message 1: Shown to players who already claimed the starter pack
Message_1_Pages 1
Message_1_Responses 1
Message_1_Response_0 1

Responses 2

// Response 0: Sets Flag 5100 = 1 -> triggers NPCCommands, then locks Message 0
Response_0_Rewards 1
Response_0_Reward_0_Type Flag_Bool
Response_0_Reward_0_ID 5100
Response_0_Reward_0_Value True

// Response 1: Goodbye
Response_1_Dialogue 0
```

**Dialogue Localization — `Bundles/NPCs/Dialogues/Supply_Dialogue/English.dat`**
```text
Message_0_Page_0 Welcome to the safezone! Need starter gear?
Message_1_Page_0 You already received your starter supplies. Stay safe out there!
Response_0 Claim starter supplies
Response_1 Goodbye
```

**Matching `NPCCommands.configuration.xml` Binding:**
```xml
<Binding>
  <QuestFlagId>5100</QuestFlagId>
  <TargetValue>1</TargetValue>
  <MatchAnyValue>false</MatchAnyValue>
  <RunAsConsole>true</RunAsConsole>
  <CooldownSeconds>5</CooldownSeconds>
  <ResetFlagAfterTrigger>false</ResetFlagAfterTrigger>
  <RequiredPermission />
  <CommandLines>
    <Command>give {steamid} 16</Command>
    <Command>experience {steamid} 500</Command>
    <Command>say {name} claimed their starter supplies!</Command>
  </CommandLines>
</Binding>
```

---

### Example 2 — Running a Command as the Player (`RunAsConsole = false`)

Let an NPC act as an interactive menu button for existing player commands (such as `/wallet`, `/kit`, or `/home`), while respecting the player's own RocketMod permissions.

**Dialogue Response (`Bundles/NPCs/Dialogues/Menu_Dialogue/Asset.dat`):**
```text
GUID b2c3d4e5f64789a1b2c3d4e5f60003
Type Dialogue
ID 2002

Messages 1
Message_0_Pages 1
Message_0_Responses 1
Message_0_Response_0 0

Responses 1
Response_0_Rewards 1
Response_0_Reward_0_Type Flag_Short
Response_0_Reward_0_ID 5105
Response_0_Reward_0_Value 2
Response_0_Reward_0_Modification Assign
```

**`English.dat`:**
```text
Message_0_Page_0 Want to check your account balance?
Response_0 Check my wallet
```

**Matching `NPCCommands.configuration.xml` Binding:**
```xml
<Binding>
  <QuestFlagId>5105</QuestFlagId>
  <TargetValue>2</TargetValue>
  <MatchAnyValue>false</MatchAnyValue>
  <RunAsConsole>false</RunAsConsole>
  <CooldownSeconds>2</CooldownSeconds>
  <ResetFlagAfterTrigger>true</ResetFlagAfterTrigger>
  <RequiredPermission />
  <CommandLines>
    <Command>wallet</Command>
  </CommandLines>
</Binding>
```

---

### Example 3 — Repeatable VIP Service NPC (`RequiredPermission` + `CooldownSeconds` + `ResetFlagAfterTrigger`)

Create a repeatable Medic/Repair NPC restricted to VIPs (`vip.medic`). Even though `RunAsConsole` is `true` (so `heal` works for players without granting them `/heal` anywhere else), `RequiredPermission` ensures only players with `vip.medic` can trigger it, `CooldownSeconds` blocks spam-clicking, and `ResetFlagAfterTrigger` cleans up the flag immediately.

**Dialogue Response (`Asset.dat` snippet):**
```text
Response_0_Rewards 1
Response_0_Reward_0_Type Flag_Short
Response_0_Reward_0_ID 5120
Response_0_Reward_0_Value 1
Response_0_Reward_0_Modification Assign
```

**Matching `NPCCommands.configuration.xml` Binding:**
```xml
<Binding>
  <QuestFlagId>5120</QuestFlagId>
  <TargetValue>1</TargetValue>
  <MatchAnyValue>false</MatchAnyValue>
  <RunAsConsole>true</RunAsConsole>
  <CooldownSeconds>60</CooldownSeconds>
  <ResetFlagAfterTrigger>true</ResetFlagAfterTrigger>
  <RequiredPermission>vip.medic</RequiredPermission>
  <CommandLines>
    <Command>heal {steamid}</Command>
  </CommandLines>
</Binding>
```

---

### Example 4 — Multi-Option NPC Dialogue (Single Flag ID, Multiple Values)

Use one `QuestFlagId` (`5110`) with different `TargetValue` actions for each dialogue choice (e.g., choosing a faction or travel destination).

**Dialogue `Asset.dat`:**
```text
GUID c3d4e5f64789a1b2c3d4e5f60004
Type Dialogue
ID 2003

Messages 1
Message_0_Pages 1
Message_0_Responses 2
Message_0_Response_0 0
Message_0_Response_1 1

Responses 2
Response_0_Rewards 1
Response_0_Reward_0_Type Flag_Short
Response_0_Reward_0_ID 5110
Response_0_Reward_0_Value 1
Response_0_Reward_0_Modification Assign

Response_1_Rewards 1
Response_1_Reward_0_Type Flag_Short
Response_1_Reward_0_ID 5110
Response_1_Reward_0_Value 2
Response_1_Reward_0_Modification Assign
```

**Matching `NPCCommands.configuration.xml` Bindings:**
```xml
<Binding>
  <QuestFlagId>5110</QuestFlagId>
  <TargetValue>1</TargetValue>
  <RunAsConsole>true</RunAsConsole>
  <CooldownSeconds>10</CooldownSeconds>
  <ResetFlagAfterTrigger>true</ResetFlagAfterTrigger>
  <CommandLines>
    <Command>teleport {steamid} Seattle</Command>
  </CommandLines>
</Binding>
<Binding>
  <QuestFlagId>5110</QuestFlagId>
  <TargetValue>2</TargetValue>
  <RunAsConsole>true</RunAsConsole>
  <CooldownSeconds>10</CooldownSeconds>
  <ResetFlagAfterTrigger>true</ResetFlagAfterTrigger>
  <CommandLines>
    <Command>teleport {steamid} Everett</Command>
  </CommandLines>
</Binding>
```

---

### Example 5 — Quest Completion & Wildcard Progress Counter (`MatchAnyValue`)

When an Unturned quest (`Quest` ID `2100`) completes, Unturned automatically sets flag `2100` to `1` — no extra `Flag_Short` reward needed. Meanwhile, `MatchAnyValue = true` lets you react to every increment of a counter flag (`5130`) using `{value}`.

**Quest Turn-In Binding (`ID 2100`):**
```xml
<Binding>
  <QuestFlagId>2100</QuestFlagId>
  <TargetValue>1</TargetValue>
  <RunAsConsole>true</RunAsConsole>
  <CommandLines>
    <Command>sendmoney {steamid} 250</Command>
    <Command>say {name} completed the Ranger Bounty quest!</Command>
  </CommandLines>
</Binding>
```

**Wildcard Progress Counter Binding (`Flag 5130`, `MatchAnyValue = true`):**
```xml
<Binding>
  <QuestFlagId>5130</QuestFlagId>
  <TargetValue>0</TargetValue>
  <MatchAnyValue>true</MatchAnyValue>
  <RunAsConsole>true</RunAsConsole>
  <CooldownSeconds>1</CooldownSeconds>
  <CommandLines>
    <Command>say {name} reached milestone step {value}!</Command>
  </CommandLines>
</Binding>
```

---

## Troubleshooting

- **Commands did not run when clicking an NPC option:** Enable `TraceExecution = true` and run `/rocket reload` to see exact matches, permission rejections, and active cooldowns in the console without turning off `SilentMode`.
- **Test without waiting for NPCs or enabling `Cheats`:** Vanilla `/flag` requires `Cheats` enabled and slash syntax (`/flag <player>/<id>/<value>`). Instead, run `/npcc test <player> <flagId> <value>` or `/npcc setflag <player> <flagId> <value>` directly.
- **Asset errors on server boot:** Check `U3DS/Logs/Server_*.log` for missing `ID >= 2000`, missing `English.dat` lines, or forgotten `Reward_#_Modification Assign` properties.

---

## AI Prompt for Generating NPCs

If you want an AI assistant to generate ready-to-use Unturned NPC files and matching `NPCCommands.configuration.xml` rules for you, copy and customize the prompt below:

```text
Create a complete Unturned NPC setup compatible with the NPCCommands RocketMod plugin.

What I want this NPC to do:
- NPC Role / Theme: [e.g., Safezone Kit Officer / VIP Medic / Quest Rewarder]
- Options / Buttons: [describe each dialogue button, condition, cooldown, permission, and server/player command]
- Starting Asset ID: [e.g., 2010] and Starting Flag ID: [e.g., 5200]

Strict Unturned .dat & NPCCommands rules to follow:
1. Generate separate code blocks for each file:
   - Bundles/NPCs/Characters/<Name>/Asset.dat and English.dat (Type NPC)
   - Bundles/NPCs/Dialogues/<Name>/Asset.dat and English.dat (Type Dialogue)
   - (If needed) Bundles/NPCs/Quests/<Name>/Asset.dat and English.dat (Type Quest)
   - Matching <Binding> entries for NPCCommands.configuration.xml
2. Use ID >= 2000 for all custom assets and unique 32-char lowercase hex GUIDs.
3. Use space-separated Key Value format in both Asset.dat and English.dat (not '=').
4. Always include Reward_#_Modification Assign (or Increment/Decrement) when using Reward_#_Type Flag_Short. Remember Flag_Bool True maps to 1 and False maps to 0.
5. Avoid flag ID collisions with Quest IDs (completing Quest ID N automatically sets flag N = 1).
6. In NPCCommands CommandLines:
   - Strip leading '/'.
   - Always use {steamid} for player-targeted commands (give {steamid} ..., heal {steamid}, teleport {steamid} ...) and reserve {name} only for chat/say messages.
   - Available placeholders: {steamid}, {name}, {flag}, {value}.
   - Output exact XML <Binding> fields: QuestFlagId, TargetValue, MatchAnyValue, RunAsConsole, CooldownSeconds, ResetFlagAfterTrigger, RequiredPermission, CommandLines (<Command>).
   - For repeatable NPC actions, set CooldownSeconds (> 0) and ResetFlagAfterTrigger = true so click-spam is prevented without requiring Cheats.
```

---

## Support & Contact

- **Discord:** `nasiva`
- **Source & Issues:** [GitHub Repository](https://github.com/NasivaTR/NPCCommands)

## License & Disclaimer

Licensed under the **[MIT License](./LICENSE)**. Provided **"as is"**, without warranty or liability of any kind.

