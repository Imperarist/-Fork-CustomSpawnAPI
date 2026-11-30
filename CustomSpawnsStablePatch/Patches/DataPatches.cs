using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using CustomSpawns.Data.Model.Reward;
using CustomSpawns.Data.Reader.Impl;
using CustomSpawns.ModIntegration;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;

namespace CustomSpawnsStablePatch.Patches
{
    /**
     * A target faction set twice, in one Diplomacy.xml or by two sub mods (usually the same mod installed
     * twice), throws on Dictionary.Add and drops the rest of that file. The first entry now wins; duplicates
     * across sub mods are reported.
     */
    internal static class DiplomacyDuplicatePatch
    {
        private static readonly List<string> CrossSubModDuplicates = new();
        private static MethodInfo? _addKeepFirst;
        private static MethodInfo? _addKeepFirstReported;
        private static int _replaced;

        public static void Apply(Harmony harmony)
        {
            _addKeepFirst = AccessTools.Method(typeof(DiplomacyDuplicatePatch), nameof(AddKeepFirst));
            _addKeepFirstReported = AccessTools.Method(typeof(DiplomacyDuplicatePatch), nameof(AddKeepFirstReported));
            Type reader = typeof(DiplomacyDataReader);

            _replaced = 0;
            harmony.Patch(PatchReporter.Require(AccessTools.Method(reader, "ConstructListFromXML"),
                    "DiplomacyDataReader.ConstructListFromXML"),
                transpiler: PatchReporter.Hook(typeof(DiplomacyDuplicatePatch), nameof(WithinFileTranspiler)));
            harmony.Patch(PatchReporter.Require(AccessTools.Method(reader, "LoadDiplomacyDataFromAllSubMods"),
                    "DiplomacyDataReader.LoadDiplomacyDataFromAllSubMods"),
                transpiler: PatchReporter.Hook(typeof(DiplomacyDuplicatePatch), nameof(AcrossSubModsTranspiler)),
                postfix: PatchReporter.Hook(typeof(DiplomacyDuplicatePatch), nameof(ReportDuplicates)));
            if (_replaced < 2)
            {
                throw new InvalidOperationException("Dictionary.Add calls not found in DiplomacyDataReader");
            }
        }

        private static IEnumerable<CodeInstruction> WithinFileTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            return ReplaceDictionaryAdd(instructions, _addKeepFirst!);
        }

        private static IEnumerable<CodeInstruction> AcrossSubModsTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            return ReplaceDictionaryAdd(instructions, _addKeepFirstReported!);
        }

        /** Swaps dictionary.Add(key, value) for a static helper taking the same three stack values. */
        private static IEnumerable<CodeInstruction> ReplaceDictionaryAdd(IEnumerable<CodeInstruction> instructions,
            MethodInfo genericHelper)
        {
            foreach (CodeInstruction instruction in instructions)
            {
                if ((instruction.opcode == OpCodes.Callvirt || instruction.opcode == OpCodes.Call)
                    && instruction.operand is MethodInfo { Name: "Add" } add
                    && add.DeclaringType is { IsGenericType: true } declaring
                    && declaring.GetGenericTypeDefinition() == typeof(Dictionary<,>))
                {
                    instruction.opcode = OpCodes.Call;
                    instruction.operand = genericHelper.MakeGenericMethod(declaring.GetGenericArguments());
                    _replaced++;
                }
                yield return instruction;
            }
        }

        public static void AddKeepFirst<TKey, TValue>(Dictionary<TKey, TValue> dictionary, TKey key, TValue value)
        {
            if (!dictionary.ContainsKey(key))
            {
                dictionary.Add(key, value);
            }
        }

        public static void AddKeepFirstReported<TKey, TValue>(Dictionary<TKey, TValue> dictionary, TKey key, TValue value)
        {
            if (dictionary.ContainsKey(key))
            {
                CrossSubModDuplicates.Add(key?.ToString() ?? "?");
                return;
            }
            dictionary.Add(key, value);
        }

        private static void ReportDuplicates()
        {
            if (CrossSubModDuplicates.Count == 0)
            {
                return;
            }
            PatchReporter.Warn("CustomSpawns: diplomacy for " + string.Join(", ", CrossSubModDuplicates.Distinct()) +
                               " is set by more than one sub mod; the first one loaded is used. " +
                               "Check that the same mod is not installed twice.");
            CrossSubModDuplicates.Clear();
        }
    }

    /** Rewards are optional: a missing schema disables them with a message instead of a modal popup. */
    internal static class RewardSchemaPatch
    {
        public static void Apply(Harmony harmony)
        {
            if (AccessTools.Field(typeof(RewardDataReader), "_subModService") == null)
            {
                throw new MissingFieldException("RewardDataReader._subModService not found");
            }
            harmony.Patch(PatchReporter.Require(AccessTools.Method(typeof(RewardDataReader), "LoadRewardDataFromAllSubMods"),
                    "RewardDataReader.LoadRewardDataFromAllSubMods"),
                prefix: PatchReporter.Hook(typeof(RewardSchemaPatch), nameof(Prefix)));
        }

        private static bool Prefix(SubModService ____subModService, ref PartyRewards __result)
        {
            string schema = Path.Combine(____subModService.GetCustomSpawnsModule(), "Schema",
                "PartyRewardTemplateSchema.xsd");
            if (File.Exists(schema))
            {
                return true;
            }
            PatchReporter.Warn("CustomSpawns: reward schema not found at " + schema + ", rewards are disabled.");
            __result = new PartyRewards();
            return false;
        }
    }

    /**
     * The sub mod list is cached in a static field, so it outlives a campaign. Clear it before Custom Spawns
     * builds its services for a new campaign.
     */
    internal static class SubModCachePatch
    {
        private static FieldInfo? _cache;

        public static void Apply(Harmony harmony)
        {
            _cache = AccessTools.Field(typeof(SubModService), "_cachedSubMods")
                     ?? throw new MissingFieldException("SubModService._cachedSubMods not found");
            harmony.Patch(PatchReporter.Require(AccessTools.Method(typeof(CustomSpawns.Main), "InitializeGameStarter",
                        new[] { typeof(Game), typeof(IGameStarter) }), "Main.InitializeGameStarter"),
                prefix: PatchReporter.Hook(typeof(SubModCachePatch), nameof(Prefix)));
        }

        private static void Prefix()
        {
            _cache?.SetValue(null, null);
        }
    }
}
