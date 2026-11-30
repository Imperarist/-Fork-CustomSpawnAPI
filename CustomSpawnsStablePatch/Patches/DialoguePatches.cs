using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using CustomSpawns.Dialogues;
using CustomSpawns.Dialogues.DialogueAlgebra;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Party;

namespace CustomSpawnsStablePatch.Patches
{
    /** A condition that throws hides its line; a consequence that throws does nothing. Neither crashes. */
    internal static class DialogueExceptionPatch
    {
        public static void Apply(Harmony harmony)
        {
            Type behaviour = typeof(CustomSpawnsDialogueBehaviour);
            harmony.Patch(PatchReporter.Require(AccessTools.Method(behaviour, "EvalulateDialogueCondition"),
                    "CustomSpawnsDialogueBehaviour.EvalulateDialogueCondition"),
                finalizer: PatchReporter.Hook(typeof(DialogueExceptionPatch), nameof(ConditionFinalizer)));
            harmony.Patch(PatchReporter.Require(AccessTools.Method(behaviour, "ExecuteDialogueConsequence"),
                    "CustomSpawnsDialogueBehaviour.ExecuteDialogueConsequence"),
                finalizer: PatchReporter.Hook(typeof(DialogueExceptionPatch), nameof(ConsequenceFinalizer)));
        }

        private static Exception? ConditionFinalizer(Exception? __exception, ref bool __result)
        {
            if (__exception != null)
            {
                PatchReporter.Report(__exception, "Custom Spawns dialogue condition");
                __result = false;
            }
            return null;
        }

        private static Exception? ConsequenceFinalizer(Exception? __exception)
        {
            if (__exception != null)
            {
                PatchReporter.Report(__exception, "Custom Spawns dialogue consequence");
            }
            return null;
        }
    }

    /**
     * Custom Spawns registers its lines at int.MaxValue, above every vanilla and other mod line in the same
     * state. 200 still wins over generic lines without shutting everything else out.
     */
    internal static class DialoguePriorityPatch
    {
        private const int Priority = 200;
        private static int _replaced;

        public static void Apply(Harmony harmony)
        {
            _replaced = 0;
            harmony.Patch(PatchReporter.Require(AccessTools.Method(typeof(CustomSpawnsDialogueBehaviour), "AddDialogLine"),
                    "CustomSpawnsDialogueBehaviour.AddDialogLine"),
                transpiler: PatchReporter.Hook(typeof(DialoguePriorityPatch), nameof(Transpiler)));
            if (_replaced == 0)
            {
                throw new InvalidOperationException("no int.MaxValue priority found in AddDialogLine");
            }
        }

        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            foreach (CodeInstruction instruction in instructions)
            {
                if (instruction.opcode == OpCodes.Ldc_I4 && instruction.operand is int value && value == int.MaxValue)
                {
                    instruction.operand = Priority;
                    _replaced++;
                }
                yield return instruction;
            }
        }
    }

    /**
     * The Peace consequence takes no parameters, but the interpreter only looks for consequences that take
     * DialogueParams, so "Peace" in a dialogue XML could never be resolved. Resolve it here.
     */
    internal static class PeaceConsequencePatch
    {
        private static MethodInfo? _peace;

        public static void Apply(Harmony harmony)
        {
            _peace = PatchReporter.Require(
                AccessTools.Method(typeof(DialogueConsequenceInterpretor), "declare_peace_consequence_delegate"),
                "DialogueConsequenceInterpretor.declare_peace_consequence_delegate");
            if (_peace.GetParameters().Length != 0)
            {
                // Custom Spawns fixed it: nothing to do.
                return;
            }
            harmony.Patch(PatchReporter.Require(
                    AccessTools.Method(typeof(DialogueConsequenceInterpretor), "GetDialogueConsequence", new[] { typeof(string) }),
                    "DialogueConsequenceInterpretor.GetDialogueConsequence(string)"),
                prefix: PatchReporter.Hook(typeof(PeaceConsequencePatch), nameof(Prefix)));
        }

        private static bool Prefix(string implementor, ref DialogueConsequence __result)
        {
            if (implementor != "Peace" || _peace == null)
            {
                return true;
            }
            MethodInfo peace = _peace;
            __result = new DialogueConsequenceBare(_ => peace.Invoke(null, null), "Peace");
            return false;
        }
    }

    internal static class ConsequenceNullGuardPatch
    {
        public static void Apply(Harmony harmony)
        {
            Type interpretor = typeof(DialogueConsequenceInterpretor);
            harmony.Patch(PatchReporter.Require(AccessTools.Method(interpretor, "end_conversation_battle_consequence_delegate"),
                    "DialogueConsequenceInterpretor.end_conversation_battle_consequence_delegate"),
                prefix: PatchReporter.Hook(typeof(ConsequenceNullGuardPatch), nameof(BattlePrefix)));
            harmony.Patch(PatchReporter.Require(AccessTools.Method(interpretor, "surrender_consequence_delegate"),
                    "DialogueConsequenceInterpretor.surrender_consequence_delegate"),
                prefix: PatchReporter.Hook(typeof(ConsequenceNullGuardPatch), nameof(SurrenderPrefix)));
        }

        private static bool BattlePrefix()
        {
            // Without a conversation party there is nobody to turn hostile against.
            return PlayerEncounter.Current == null || MobileParty.ConversationParty?.Party != null;
        }

        private static bool SurrenderPrefix(DialogueParams __0, string __1)
        {
            if (!string.Equals(__1, "false", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
            if (__0?.AdversaryParty?.Party != null && __0.PlayerParty?.Party != null)
            {
                return true;
            }
            PatchReporter.Warn("CustomSpawns: cannot run the Surrender consequence, the adversary or player party is missing.");
            return false;
        }
    }
}
