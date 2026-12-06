[b]Custom Spawns API - Stable Patch[/b] is a small Harmony patch that fixes crashes in an [b]unmodified[/b] [url=https://github.com/CustomSpawnsTeam/CustomSpawns]Custom Spawns API[/url].

It loads on top of the original Custom Spawns API, so sub-mods (Fringes of Chaos, Calradia at War, ...) keep depending on Custom Spawns API as they are. Nothing has to be edited.

[size=5][b]Requirements[/b][/size]
[list]
[*]Bannerlord v1.5.7
[*]Harmony
[*]Custom Spawns API 2.3.0 (the original)
[/list]

[size=5][b]What it fixes[/b][/size]
[list]
[*]An exception in any campaign event listener of Custom Spawns no longer crashes the game. The error is reported and the campaign goes on.
[*]An exception in a Custom Spawns dialogue line no longer crashes the game. The line is hidden or does nothing.
[*]Custom Spawns dialogue lines no longer outrank every other line (priority 200 instead of the maximum).
[*]The "Peace" dialogue consequence works.
[*]The "Battle" and "Surrender" dialogue consequences no longer crash when the party is missing.
[*]A clan with no hero no longer gets a party without an owner. The spawn is skipped.
[*]A faction set twice in Diplomacy.xml, or by two sub-mods, no longer drops the rest of the file.
[*]A clan set to fight everyone now really is at war with the player: its parties pursue the player, and attacking them no longer declares the war.
[*]A missing reward schema no longer opens a popup.
[*]Smaller fixes: first-tick callbacks run on their own, the sub-mod list is refreshed on each campaign, and null party ids no longer throw.
[/list]

The first time an error is caught in a place, it is shown like a Custom Spawns error (message and Logs). Repeats only go to the game log.
When Custom Spawns API is updated, a fix that no longer fits is skipped and reported in the main menu; the other fixes still apply.

[size=5][b]Installation[/b][/size]
[list]
[*]Install Harmony and Custom Spawns API 2.3.0.
[*]Enable Custom Spawns API - Stable Patch.
[*]Load order: Harmony → Native → SandBoxCore → Sandbox → Custom Spawns API → [b]Custom Spawns API - Stable Patch[/b] → sub-mods
[/list]

If you used Custom Spawns API (Stable Fork), disable it. It is a full copy of Custom Spawns API and must not run together with the original.

[size=5][b]Source and license[/b][/size]
GNU General Public License v3.0, like Custom Spawns API. Custom Spawns API is made by the Custom Spawns Team; this patch is not an official release of theirs.
