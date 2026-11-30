using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CustomSpawnsStablePatch.Patches;
using HarmonyLib;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace CustomSpawnsStablePatch
{
    /**
     * Applies crash fixes to an unmodified Custom Spawns API with Harmony, so that sub mods keep depending on
     * the original module. Each patch is applied on its own: one that no longer finds its target is reported
     * and skipped, and the others still apply.
     */
    public class SubModule : MBSubModuleBase
    {
        private const string HarmonyId = "CustomSpawnsStablePatch";

        private readonly List<string> _loadReport = new();
        private bool _reportShown;

        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();
            CheckCustomSpawnsVersion();

            var harmony = new Harmony(HarmonyId);
            var patches = new (string Name, Action<Harmony> Apply)[]
            {
                ("event listener exceptions", ListenerExceptionPatch.Apply),
                ("dialogue exceptions", DialogueExceptionPatch.Apply),
                ("dialogue priority", DialoguePriorityPatch.Apply),
                ("Peace consequence", PeaceConsequencePatch.Apply),
                ("Battle/Surrender null guards", ConsequenceNullGuardPatch.Apply),
                ("party scan on first tick", DynamicSpawnDataInitPatch.Apply),
                ("first tick callbacks", SaveInitialiserPatch.Apply),
                ("leaderless clan spawn", LeaderlessSpawnPatch.Apply),
                ("party id null guard", IsolatePartyIdPatch.Apply),
                ("diplomacy duplicates", DiplomacyDuplicatePatch.Apply),
                ("constant war with the player", ConstantWarSymmetryPatch.Apply),
                ("missing reward schema", RewardSchemaPatch.Apply),
                ("sub mod cache", SubModCachePatch.Apply),
            };

            int failed = 0;
            foreach (var (name, apply) in patches)
            {
                try
                {
                    apply(harmony);
                }
                catch (Exception e)
                {
                    failed++;
                    _loadReport.Add("CustomSpawns Stable Patch: could not apply '" + name + "': " + e.Message);
                    Debug.Print("[CustomSpawnsStablePatch] " + name + " failed: " + e);
                }
            }

            Debug.Print("[CustomSpawnsStablePatch] applied " + (patches.Length - failed) + "/" + patches.Length +
                        " patches, " + ListenerExceptionPatch.PatchedCount + " event listeners guarded");
        }

        protected override void OnBeforeInitialModuleScreenSetAsRoot()
        {
            base.OnBeforeInitialModuleScreenSetAsRoot();
            if (_reportShown)
            {
                return;
            }
            _reportShown = true;
            foreach (string line in _loadReport)
            {
                InformationManager.DisplayMessage(new InformationMessage(line, PatchReporter.WarningColour));
            }
        }

        private void CheckCustomSpawnsVersion()
        {
            string? expected = typeof(SubModule).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
                .FirstOrDefault(a => a.Key == "TargetCustomSpawnsVersion")?.Value;
            Version actual = typeof(CustomSpawns.Main).Assembly.GetName().Version;
            if (expected == null || !Version.TryParse(expected, out Version target))
            {
                return;
            }
            if (actual.Major != target.Major || actual.Minor != target.Minor || actual.Build != target.Build)
            {
                _loadReport.Add("CustomSpawns Stable Patch was made for Custom Spawns " + expected + " but " +
                                actual.ToString(3) + " is loaded. Patches that no longer fit are skipped.");
            }
        }
    }
}
