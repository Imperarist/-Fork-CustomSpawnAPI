# Custom Spawns API - Stable Patch

A small Harmony patch module that fixes crashes in an **unmodified** [Custom Spawns API](https://github.com/CustomSpawnsTeam/CustomSpawns).

It replaces the former "Custom Spawns API (Stable Fork)" (`CustomSpawnsStable`). Unlike the fork, it loads on
top of the original module, so sub-mods (Fringes of Chaos, Calradia at War, ...) keep depending on
`CustomSpawns` and nothing has to choose between the original and a fork.

Made for Custom Spawns **2.3.0** on Bannerlord **v1.5.7**.

## What it fixes

| Problem in Custom Spawns 2.3.0 | Patch |
|---|---|
| An exception in any campaign event listener crashes the game | Every listener a Custom Spawns behaviour registers gets a finalizer that reports the exception and lets the campaign go on. Listeners are found by reading each `RegisterEvents`, so new ones are covered automatically. |
| An exception in a dialogue condition or consequence crashes the game | The line is hidden (condition) or does nothing (consequence), and the exception is reported. |
| Dialogue lines are registered at priority `int.MaxValue` | Priority 200. |
| The `Peace` consequence can never be resolved (it takes no `DialogueParams`) | Resolved by the patch. |
| `Battle` / `Surrender` consequences dereference missing parties | Skipped when the party is missing. |
| `DynamicSpawnData.Init` stops at the first null party | The null party is skipped. |
| One failing first-tick callback skips the ones after it | Each callback runs on its own. |
| A clan with no hero gets a party with no owner | The spawn is skipped with a message. |
| `IsolateMobilePartyStringID` throws on a null party or id | Returns an empty string. |
| A faction set twice in `Diplomacy.xml`, or by two sub-mods, drops the rest of the file | The first entry wins; duplicates across sub-mods are reported. |
| A missing reward schema opens a modal popup | Rewards are disabled with a message. |
| The sub-mod list is cached across campaigns | Cleared on each campaign start. |
| A clan set to fight everyone shows as hostile to the player but is treated as at peace when the player attacks it (the war is declared then) and its parties do not pursue the player | Constant war holds whichever side is asked first. |

The first time an exception is caught in a place it is shown like a Custom Spawns error (popup and
`Logs`); repeats only go to the game log.

When Custom Spawns changes, a patch that no longer finds what it patches is skipped and reported in the
main menu; the other patches still apply.

## Installation

1. Install [Harmony](https://www.nexusmods.com/mountandblade2bannerlord/mods/2006) and Custom Spawns API 2.3.0.
2. Copy `CustomSpawnsStablePatch` into Bannerlord's `Modules\`.
3. Load order: Harmony → Native → SandBoxCore → Sandbox → CustomSpawns → **CustomSpawnsStablePatch** → sub-mods.

If you used the Stable Fork (`CustomSpawnsStable`), disable it: it is a full copy of Custom Spawns and
must not run together with the original.

## Building

```powershell
.\CustomSpawnsStablePatch\package.ps1
```

Builds against the Custom Spawns source in this repository and writes the module to
`MOD_PACKAGE\CustomSpawnsStablePatch`. The build uses a temporary game folder, so the Custom Spawns module
installed in the game is not overwritten.

## License

GNU General Public License v3.0, like Custom Spawns API.
