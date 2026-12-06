# CustomSpawnsStable

A stabilized fork of [Custom Spawns API](https://github.com/CustomSpawnsTeam/CustomSpawns) for Mount & Blade II: Bannerlord, rebased on upstream **v2.3.0** (Bannerlord v1.5.7).

It adds crash prevention on top of upstream without changing the API's behaviour or XML format, so existing sub-mods (Fringes of Chaos, Calradia at War, ...) keep working.

## Changes from upstream v2.3.0

### Crash fixes
- Dialogue lines are registered at priority `200` instead of `int.MaxValue`, so they no longer outrank every other line in the same state.
- `DynamicSpawnData.Init()`: a null party is skipped (`continue`) instead of ending the scan (`return`).
- A clan with no hero to lead a party skips the spawn instead of creating a party without an owner.
- The `Peace` dialogue consequence takes `DialogueParams`, so it is found and can be used.
- Null guards in the `Battle` and `Surrender` dialogue consequences.
- `CampaignUtils.IsolateMobilePartyStringID` returns an empty string for a null party or id.
- `Diplomacy.xml`: a target repeated in a file, or set by two sub-mods, keeps its first entry instead of dropping the rest of the file. Duplicates across sub-mods are reported.

### Exception safety
- `SafeCallWrapper`: every campaign event listener of every behaviour reports its exception instead of crashing the campaign.
- Dialogue condition and consequence evaluation catch and report exceptions.
- First-tick callbacks run independently, so one failing callback no longer skips the others.
- A missing reward schema shows an in-game message instead of a modal popup.
- The static sub-mod cache is cleared on each campaign start.

### Other
- Module ID: `CustomSpawnsStable`. Do not enable it together with the original Custom Spawns API.
- Version: `2.3.0.1` (upstream 2.3.0 plus fork revision 1).

## Installation

1. Copy the `CustomSpawnsStable` folder into your Bannerlord `Modules/` directory.
2. **Disable** the original "Custom Spawns API" in the launcher.
3. **Enable** "Custom Spawns API (Stable Fork)" and load it before sub-mods.

> Saves made with fork v2.1.x or earlier were not tested with this version.

---

# CustomSpawns

 A M&B:Bannerlord mod/API to allow for spawning troops and stacks independent of the games' main spawning system.

The nexus link with more Bannerlord content can be found at https://www.nexusmods.com/mountandblade2bannerlord/mods/411?tab=description

**Each section has a bold sentence or two at the start to help those who want to read over the documentation quickly**

## Custom Spawns API vs Calradia at War Disambiguation

**Calradia at War is not any different than any other sub mod that makes use of the Custom Spawns API. It only has a different file path for easier debugging.**

Calradia at War is simply a mod that runs on top of Custom Spawns API. It is one of many mods that has been developed with the API, though it holds a "special" position in the sense that there is a version of the API that comes packaged with Calradia at War. However, the way data is loaded and handled is no different than any other Custom Spawns mod, and multiple mods may use the API at once. The only difference is that the pre-packaged version can hold the API in the same file as Calradia at War rather than needing a separate submodule file.

This was a decision for facilitating ease of use, both for the developers of the API, and for the users. File juggling by the users is kept to a minimum, and the team working on the API can quickly test features by implementing content with the API in a short workflow.

## General Use of the API and Overview

**The API replicates the XML modding workflow that Bannerlord uses for highest ease of use.**

There are 3 different file locations that you need to be concerned with to use the API. The ModuleData folder of your module, the ModuleData folder of the Custom Spawns Clean API module or Calradia at War module (both can serve as the API but neither can exist together as CaW comes with the API), and a special CustomSpawns folder (named exactly that!) which holds all your API-specific content. We will refer to the CaW/API ModuleData folder as the API ModuleData folder.

We created an XML-based API to replicate the Bannerlord modding process. Here is a general overview of all the files you will be working with:

The API ModuleData folder houses all the config files (config.xml, custom_spawns_campaign_data_config.xml, and prisoner_recruitment_config.xml). The config.xml folder pertains to the mod in general, custom_spawns_campaign_data_config.xml pertains to specific campaign behaviours such as Devestation, and prisoner_recruitment_config.xml pertains to lords and garrisons automatically recruiting their own prisoners. All mods that use custom spawns share the same config file, and players changing values inside these config files affect all the mods.

Your ModuleData folder will hold content that Bannerlord code parses through, such as the Lords, Factions, etc. These are the files that you will have to link through your **SubModule.xml** file. Of specific interest to us is the XML file that you will create to specify Troop/Party Templates. This is done no different than how the game does it, so feel free to look at TaleWorld's implementation inside the Sandbox Module (look inside ModuleData/partyTemplates.xml).

The CustomSpawns folder must be placed directly under your Module folder. Currently, it contains the CustomDailySpawn.xml, CustomSpawnsSubMod.xml, Diplomacy.xml, CustomDialogue.xml, and NameSignifiers.xml files. 

Priority patrol, raid, and siege configuration is documented in [Priority party behaviour XML API](docs/party-behaviour-api.md).

Invasions, spawns that land, found a realm and conquer kingdom after kingdom, are explained in [Invasions](docs/invasions.md).

