[h1]Overview[/h1]
The original Custom Spawns API is no longer available on Steam Workshop. [b]This mod provides Custom Spawns API 2.3.0 on the Workshop[/b]: it is a stabilized fork of [url=https://github.com/CustomSpawnsTeam/CustomSpawns]Custom Spawns API[/url] 2.3.0 (village raids, invasions and the other 2.3.0 features are included), and Workshop sub-mods such as Fringes of Chaos depend on it directly.
For details about the Custom Spawns API itself, please refer to the original project linked above.

[b]Changed in v2.3.0.1:[/b] this mod used to be a replacement you swapped in for the original Custom Spawns API (based on Custom Spawns API 2.1.0). It is now based on 2.3.0, and Fringes of Chaos and Fringes of Chaos Lite require it on the Workshop. Saves in progress with v2.1.x were not tested with this version; v2.1.x stays available on [url=NEXUS_URL]Nexus Mods[/url].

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

[h1]Final Version[/h1]
[b]v2.3.0.1 is the last update of this fork.[/b] It will not follow later versions of Custom Spawns API.
The original Custom Spawns API is no longer available on Steam Workshop, so this fork stays here for Workshop users of sub-mods such as Fringes of Chaos.
If you can use Nexus Mods, the recommended setup is the original [b]Custom Spawns API 2.3.0[/b] together with [b]Custom Spawns API - Stable Patch[/b]. The patch applies the same fixes on top of the original and will follow its updates.

[h1]Important Notes[/h1]
[list]
[*] [b]Compatible with existing Custom Spawns sub-mods[/b] (e.g., Fringes of Chaos, Calradia at War). The XML format is unchanged.
[*] [b]Do NOT enable both this mod and the original Custom Spawns API at the same time![/b] They share the same namespace and will conflict, causing crashes.
[*] Do not use this mod together with Custom Spawns API - Stable Patch either. The patch is for the original Custom Spawns API.
[*] Supported game version: [b]v1.5.7[/b]
[*] Saves made with this fork v2.1.x or earlier were not tested with this version.
[/list]

[h1]How to Use[/h1]
[b]Fringes of Chaos v1.2.0 and Fringes of Chaos Lite v1.1.4 or later work with this fork as they are.[/b] You no longer need to edit their SubModule.xml.
[olist]
[*] Install this mod and the sub-mod.
[*] In the launcher, make sure the original Custom Spawns API is [b]disabled[/b], and both this mod and your sub-mod are [b]enabled[/b].
[*] Load order: Harmony → Native → SandBoxCore → Sandbox → [b]CustomSpawnsStable[/b] → Sub-mods (e.g., FringesofChaos)
[/olist]

Other sub-mods that depend on Custom Spawns API list the original module ID in their SubModule.xml. You need to change this to point to this fork instead:
[olist]
[*] Open the sub-mod's installation folder.
[*] Open its [b]SubModule.xml[/b] in a text editor.
[*] Find all occurrences of [b]CustomSpawns[/b] in both the [b]DependedModules[/b] and [b]DependedModuleMetadatas[/b] sections, and replace them with [b]CustomSpawnsStable[/b].
[/olist]

[h1]Other[/h1]
If you experience crashes or issues caused by this mod, please leave a comment below or start a discussion thread.

This mod is released under the [b]GPL-3.0 license[/b], the same as the original Custom Spawns API.
Source code: [url=https://github.com/Imperarist/-Fork-CustomSpawnAPI]GitHub[/url]
