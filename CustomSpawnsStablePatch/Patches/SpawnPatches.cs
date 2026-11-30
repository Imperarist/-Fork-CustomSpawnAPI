using System;
using System.Collections.Generic;
using CustomSpawns.Data.Dao;
using CustomSpawns.Spawn;
using CustomSpawns.UtilityBehaviours;
using CustomSpawns.Utils;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;

namespace CustomSpawnsStablePatch.Patches
{
    /**
     * DynamicSpawnData.Init returns at the first null party instead of skipping it, which leaves every party
     * after it unregistered. Same body, with the null skipped.
     */
    internal static class DynamicSpawnDataInitPatch
    {
        private static Action<DynamicSpawnData, MobileParty>? _addCustomSpawn;

        public static void Apply(Harmony harmony)
        {
            _addCustomSpawn = AccessTools.MethodDelegate<Action<DynamicSpawnData, MobileParty>>(
                PatchReporter.Require(AccessTools.Method(typeof(DynamicSpawnData), "AddCustomSpawn"),
                    "DynamicSpawnData.AddCustomSpawn"));
            RequireField("_spawnDao");
            RequireField("_spawnPartyTemplateIds");
            RequireField("_spawnSubPartyTemplateIds");
            harmony.Patch(PatchReporter.Require(AccessTools.Method(typeof(DynamicSpawnData), "Init"), "DynamicSpawnData.Init"),
                prefix: PatchReporter.Hook(typeof(DynamicSpawnDataInitPatch), nameof(Prefix)));
        }

        private static void RequireField(string name)
        {
            if (AccessTools.Field(typeof(DynamicSpawnData), name) == null)
            {
                throw new MissingFieldException("DynamicSpawnData." + name + " not found");
            }
        }

        private static bool Prefix(DynamicSpawnData __instance, SpawnDao ____spawnDao,
            ref ISet<string> ____spawnPartyTemplateIds, ref ISet<string> ____spawnSubPartyTemplateIds)
        {
            ____spawnPartyTemplateIds = ____spawnDao.FindAllPartyTemplateId();
            ____spawnSubPartyTemplateIds = ____spawnDao.FindAllSubPartyTemplateId();
            foreach (MobileParty mobileParty in MobileParty.All)
            {
                if (mobileParty == null)
                {
                    continue;
                }
                _addCustomSpawn!(__instance, mobileParty);
            }
            return false;
        }
    }

    /** One failing first-tick callback no longer keeps the callbacks after it from running. */
    internal static class SaveInitialiserPatch
    {
        public static void Apply(Harmony harmony)
        {
            if (AccessTools.Field(typeof(SaveInitialiser), "_actions") == null
                || AccessTools.Field(typeof(SaveInitialiser), "_alreadyRun") == null)
            {
                throw new MissingFieldException("SaveInitialiser fields not found");
            }
            harmony.Patch(PatchReporter.Require(AccessTools.Method(typeof(SaveInitialiser), "TickBehaviour"),
                    "SaveInitialiser.TickBehaviour"),
                prefix: PatchReporter.Hook(typeof(SaveInitialiserPatch), nameof(Prefix)));
        }

        private static bool Prefix(List<Action> ____actions, ref bool ____alreadyRun)
        {
            if (____alreadyRun)
            {
                return false;
            }
            ____alreadyRun = true;
            foreach (Action action in ____actions)
            {
                try
                {
                    action();
                }
                catch (Exception e)
                {
                    PatchReporter.Report(e, "first campaign tick callback " + PatchReporter.Describe(action.Method));
                }
            }
            return false;
        }
    }

    /**
     * A clan with neither a leader nor any hero would get a party component with no owner, which breaks later
     * on the map rather than at the spawn. Skip the spawn instead.
     */
    internal static class LeaderlessSpawnPatch
    {
        public static void Apply(Harmony harmony)
        {
            harmony.Patch(PatchReporter.Require(AccessTools.Method(typeof(Spawner), nameof(Spawner.SpawnParty)), "Spawner.SpawnParty"),
                prefix: PatchReporter.Hook(typeof(LeaderlessSpawnPatch), nameof(Prefix)));
        }

        private static bool Prefix(Clan __1, PartyTemplateObject __2, ref MobileParty? __result)
        {
            if (__1 == null || __1.IsBanditFaction || __1.Leader != null || __1.Heroes.Count > 0)
            {
                return true;
            }
            PatchReporter.Warn("CustomSpawns: clan " + __1.StringId + " has no hero to lead " +
                               (__2?.StringId ?? "a party") + ", so it is not spawned.");
            __result = null;
            return false;
        }
    }

    internal static class IsolatePartyIdPatch
    {
        public static void Apply(Harmony harmony)
        {
            var prefix = PatchReporter.Hook(typeof(IsolatePartyIdPatch), nameof(Prefix));
            harmony.Patch(PatchReporter.Require(AccessTools.Method(typeof(CampaignUtils),
                    nameof(CampaignUtils.IsolateMobilePartyStringID), new[] { typeof(MobileParty) }),
                    "CampaignUtils.IsolateMobilePartyStringID(MobileParty)"), prefix: prefix);
            harmony.Patch(PatchReporter.Require(AccessTools.Method(typeof(CampaignUtils),
                    nameof(CampaignUtils.IsolateMobilePartyStringID), new[] { typeof(string) }),
                    "CampaignUtils.IsolateMobilePartyStringID(string)"), prefix: prefix);
        }

        private static bool Prefix(object? __0, ref string __result)
        {
            if (__0 is null || __0 is MobileParty { StringId: null } || __0 is string { Length: 0 })
            {
                __result = string.Empty;
                return false;
            }
            return true;
        }
    }
}
