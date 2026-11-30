using System;
using System.Collections.Generic;
using System.Reflection;
using CustomSpawns.Utils;
using HarmonyLib;
using TaleWorlds.Library;

namespace CustomSpawnsStablePatch
{
    internal static class PatchReporter
    {
        public static readonly Color WarningColour = Color.ConvertStringToColor("#FF8F00FF");

        private static readonly MessageBoxService MessageBoxService = new();
        private static readonly Dictionary<string, int> Occurrences = new();
        private static readonly HashSet<string> Warned = new();

        /**
         * The first exception of a context is shown the way Custom Spawns shows its own errors (popup and log).
         * Repeats only go to the game log: a listener that fails every hour would otherwise flood the screen.
         */
        public static void Report(Exception e, string context)
        {
            try
            {
                Occurrences.TryGetValue(context, out int count);
                Occurrences[context] = ++count;
                if (count == 1)
                {
                    MessageBoxService.ShowCustomSpawnsErrorMessage(e, context + " (caught by CustomSpawns Stable Patch)");
                }
                else
                {
                    Debug.Print("[CustomSpawnsStablePatch] " + context + " failed again (" + count + " times): " + e.Message);
                }
            }
            catch
            {
                // Reporting must never be the thing that crashes the campaign.
            }
        }

        /** Shows a warning once per distinct text. */
        public static void Warn(string message)
        {
            if (!Warned.Add(message))
            {
                return;
            }
            Debug.Print("[CustomSpawnsStablePatch] " + message);
            try
            {
                InformationManager.DisplayMessage(new InformationMessage(message, WarningColour));
            }
            catch
            {
                // InformationManager may not be ready this early; the game log still has it.
            }
        }

        public static string Describe(MethodBase method)
        {
            return (method.DeclaringType?.FullName ?? "?") + "." + method.Name;
        }

        public static MethodInfo Require(MethodInfo? method, string description)
        {
            return method ?? throw new MissingMethodException(description + " not found");
        }

        public static HarmonyMethod Hook(Type type, string name)
        {
            return new HarmonyMethod(Require(AccessTools.Method(type, name), type.Name + "." + name));
        }
    }
}
