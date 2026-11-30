using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using TaleWorlds.CampaignSystem;

namespace CustomSpawnsStablePatch.Patches
{
    /**
     * An exception escaping a campaign event listener crashes the game. Every method that a Custom Spawns
     * behaviour passes to CampaignEvents in RegisterEvents gets a finalizer that reports the exception and
     * swallows it.
     *
     * The listeners are found by reading RegisterEvents for the method pointers it loads (ldftn), so listeners
     * added by later Custom Spawns versions are covered without changing this patch.
     */
    internal static class ListenerExceptionPatch
    {
        public static int PatchedCount { get; private set; }

        public static void Apply(Harmony harmony)
        {
            Assembly customSpawns = typeof(CustomSpawns.Main).Assembly;
            var finalizer = PatchReporter.Hook(typeof(ListenerExceptionPatch), nameof(Finalizer));
            var listeners = new HashSet<MethodInfo>();

            foreach (Type type in AccessTools.GetTypesFromAssembly(customSpawns))
            {
                if (type.IsAbstract || !typeof(CampaignBehaviorBase).IsAssignableFrom(type))
                {
                    continue;
                }
                MethodInfo? registerEvents = AccessTools.DeclaredMethod(type, nameof(CampaignBehaviorBase.RegisterEvents));
                if (registerEvents == null)
                {
                    continue;
                }
                foreach (var instruction in PatchProcessor.ReadMethodBody(registerEvents))
                {
                    if ((instruction.Key == OpCodes.Ldftn || instruction.Key == OpCodes.Ldvirtftn)
                        && instruction.Value is MethodInfo listener
                        && listener.DeclaringType?.Assembly == customSpawns
                        && !listener.ContainsGenericParameters)
                    {
                        listeners.Add(listener);
                    }
                }
            }

            if (listeners.Count == 0)
            {
                throw new InvalidOperationException("no event listeners found in Custom Spawns behaviours");
            }
            foreach (MethodInfo listener in listeners)
            {
                harmony.Patch(listener, finalizer: finalizer);
            }
            PatchedCount = listeners.Count;
        }

        private static Exception? Finalizer(Exception? __exception, MethodBase __originalMethod)
        {
            if (__exception != null)
            {
                PatchReporter.Report(__exception, PatchReporter.Describe(__originalMethod));
            }
            return null;
        }
    }
}
