# CustomSpawnsStable

A stabilized fork of [Custom Spawns API](https://github.com/CustomSpawnsTeam/CustomSpawns) for Mount & Blade II: Bannerlord.

This fork focuses on crash prevention and exception safety while maintaining full compatibility with existing Custom Spawns sub-mods (e.g., Fringes of Chaos, Calradia at War).

## Why This Fork?

The original Custom Spawns API has several unhandled exceptions and null reference issues that can cause crashes or disrupt gameplay. This fork wraps all critical code paths with exception safety, adds null guards, and fixes known bugs — without changing the API's behavior or XML format.

**If you use any Custom Spawns sub-mod, you can replace the original API with this fork as a drop-in replacement.**

## Changes from Original

### Phase 1 — Critical Fixes
- Dialogue priority reduced from `int.MaxValue` to `200` (prevents dialogue system conflicts)
- `DynamicSpawnData.Init()`: `return` → `continue` (one bad entry no longer blocks all spawns)
- Null leader guard in party spawn factories (4 files)
- Missing `DialogueParams` parameter in `declare_peace` consequence
- Null guards for battle/surrender dialogue consequences

### Phase 2 — Important Fixes
- `CampaignUtils.IsolateMobilePartyStringID` null guard
- `PartySizeCalculatedSubject.ClearObservers()` on reload
- `SubModService.ClearCache()` on reload
- `HourlyPatrolAroundSpawnBehaviour`: `return` → `continue`

### Phase 3 — Exception Safety
- `SafeCallWrapper` utility (catches exceptions in all event handlers, reports via MessageBox)
- All 11 `CampaignBehaviorBase.RegisterEvents` handlers wrapped with SafeCall
- Dialogue condition/consequence evaluation wrapped with try-catch
- `DevestationMetricData`: config null fallback, division-by-zero guard, null settlement guard
- `SpawnBehaviour.ComputeChanceSpawn`: null/key-missing guards
- `RewardDataReader`: schema-not-found demoted from modal popup to log message

### Other Changes
- Module ID: `CustomSpawnsStable` (coexistence with original is NOT supported)
- Target game version: v1.3.14
- Harmony: 2.4.2

## Installation

1. Copy the `CustomSpawnsStable` folder into your Bannerlord `Modules/` directory
2. **Disable** the original "Custom Spawns API" in the launcher
3. **Enable** "Custom Spawns API (Stable Fork)" in the launcher
4. Load order: Harmony → Native → SandBoxCore → Sandbox → **CustomSpawnsStable** → (sub-mods like FringesofChaos)

> **Warning:** Do not enable both the original CustomSpawns and this fork simultaneously.

## Building from Source

```bash
dotnet restore CustomSpawns.sln
dotnet build CustomSpawns.sln --configuration Release
```

The output DLL is at `CustomSpawns/bin/x64/Release/netstandard2.0/CustomSpawns.dll`.

Requirements:
- .NET SDK (for .NET Standard 2.0)
- NuGet packages are restored automatically (Bannerlord reference assemblies, Harmony, etc.)
- No local Bannerlord installation required for building

## Compatibility

- Bannerlord v1.3.14 (should work with nearby versions)
- All existing Custom Spawns sub-mods (XML format unchanged)
- Harmony 2.4.2

## License

This project is licensed under the **GNU General Public License v3.0** — the same license as the original Custom Spawns API.

See [LICENSE](LICENSE) for the full text.

## Credits

- **[CustomSpawnsTeam](https://github.com/CustomSpawnsTeam)** — Original Custom Spawns API
- Original Nexus page: https://www.nexusmods.com/mountandblade2bannerlord/mods/411
