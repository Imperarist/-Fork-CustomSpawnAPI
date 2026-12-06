[size=5][b]Overview[/b][/size]
This mod is a stabilized fork of [url=https://github.com/CustomSpawnsTeam/CustomSpawns]Custom Spawns API[/url], now based on Custom Spawns API [b]2.3.0[/b] (village raids, invasions and the other 2.3.0 features are included).
For details about the Custom Spawns API itself, please refer to the original project linked above.

This version fixes several known issues that can cause crashes or disrupt gameplay:
[list]
[*] Unhandled exceptions in event handlers that could crash the game during map ticks
[*] Null reference errors in spawn and dialogue systems
[*] Dialogue priority conflict (reduced from max value to 200)
[*] Missing null guards in party spawn factories
[*] A faction set twice in Diplomacy.xml (or by two sub-mods) dropping the rest of the file
[*] Clans set to fight everyone showing as hostile to the player without pursuing them, and attacking them declaring war on the player's behalf
[*] Modal error popups appearing for non-critical issues (e.g., reward schema not configured)
[/list]

All critical code paths are now wrapped with exception safety — if an error occurs, it is logged as an in-game message instead of crashing.

[size=5][b]Final Version - consider the Stable Patch instead[/b][/size]
[b]v2.3.0.1 is the last update of this fork.[/b] It will not follow later versions of Custom Spawns API.
On Nexus Mods, the recommended setup is the original [b]Custom Spawns API 2.3.0[/b] together with [b]Custom Spawns API - Stable Patch[/b]. The patch applies the same fixes on top of the original, so sub-mods keep depending on the original Custom Spawns API, and it will follow the original's updates.
This fork stays available for Steam Workshop users (the original is no longer on the Workshop) and for anyone who needs an older version of the fork. Older versions are in the Files tab.

[size=5][b]Important Notes[/b][/size]
[list]
[*] [b]Compatible with existing Custom Spawns sub-mods[/b] (e.g., Fringes of Chaos, Calradia at War). The XML format is unchanged.
[*] [b]Do NOT enable both this mod and the original Custom Spawns API at the same time![/b] They share the same namespace and will conflict, causing crashes.
[*] Do not use this mod together with Custom Spawns API - Stable Patch either. The patch is for the original Custom Spawns API.
[*] Supported game version: [b]v1.5.7[/b]. Older game versions: see the older files.
[*] Saves made with this fork v2.1.x or earlier were not tested with this version.
[/list]

[size=5][b]Version history[/b][/size]
[list]
[*] [b]v2.3.0.1[/b] - Bannerlord v1.5.7. Rebased on Custom Spawns API 2.3.0. Final version.
[*] [b]v2.1.1[/b] - Bannerlord v1.5.7. Based on Custom Spawns API 2.1.0.
[*] [b]v2.1.0[/b] - Bannerlord v1.3.14, later updated for v1.4.5. Based on Custom Spawns API 2.1.0.
[/list]

[size=5][b]How to Use[/b][/size]
[b]Fringes of Chaos v1.2.0 and Fringes of Chaos Lite v1.1.4 or later work with this fork as they are.[/b] You no longer need to edit their SubModule.xml.
[list=1]
[*] Copy the [b]CustomSpawnsStable[/b] folder into your Bannerlord [b]Modules[/b] folder, and install the sub-mod.
[*] In the launcher, make sure the original Custom Spawns API is [b]disabled[/b], and both this mod and your sub-mod are [b]enabled[/b].
[*] Load order: Harmony → Native → SandBoxCore → Sandbox → [b]CustomSpawnsStable[/b] → Sub-mods (e.g., FringesofChaos)
[/list]

Other sub-mods that depend on Custom Spawns API list the original module ID in their SubModule.xml. You need to change this to point to this fork instead:
[list=1]
[*] Open the sub-mod's installation folder.
[*] Open its [b]SubModule.xml[/b] in a text editor.
[*] Find all occurrences of [b]CustomSpawns[/b] in both the [b]DependedModules[/b] and [b]DependedModuleMetadatas[/b] sections, and replace them with [b]CustomSpawnsStable[/b].
[/list]

[size=5][b]Other[/b][/size]
If you experience crashes or issues caused by this mod, please post in the Posts or Bugs tab.

This mod is released under the [b]GPL-3.0 license[/b], the same as the original Custom Spawns API. Custom Spawns API is made by the Custom Spawns Team; this fork is not an official release of theirs.
Source code: [url=https://github.com/Imperarist/-Fork-CustomSpawnAPI]GitHub[/url]
