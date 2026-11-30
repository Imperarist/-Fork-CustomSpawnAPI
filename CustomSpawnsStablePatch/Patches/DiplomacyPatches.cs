using System;
using CustomSpawns.Diplomacy;
using HarmonyLib;
using TaleWorlds.CampaignSystem;

namespace CustomSpawnsStablePatch.Patches
{
    /**
     * CustomSpawnsDiplomacyModel.IsAtConstantWar is not symmetric when one side is the player. Asked with the
     * Custom Spawns clan first, a clan configured to fight everyone is at constant war with the player, so the
     * map shows it as hostile and reconciliation never declares the war. Asked with the player first, the rule
     * that keeps the player from declaring war or peace on a Custom Spawns clan answers "no policy", so the
     * native checks that put the player's faction first (attacking a party, AI pursuit) see peace and declare
     * war on the player's behalf. A constant war holds whichever side is asked first.
     */
    internal static class ConstantWarSymmetryPatch
    {
        [ThreadStatic]
        private static bool _inReverse;

        public static void Apply(Harmony harmony)
        {
            harmony.Patch(PatchReporter.Require(AccessTools.Method(typeof(CustomSpawnsDiplomacyModel), "IsAtConstantWar",
                        new[] { typeof(IFaction), typeof(IFaction) }),
                    "CustomSpawnsDiplomacyModel.IsAtConstantWar"),
                postfix: PatchReporter.Hook(typeof(ConstantWarSymmetryPatch), nameof(Postfix)));
        }

        private static void Postfix(CustomSpawnsDiplomacyModel __instance, IFaction attacker, IFaction enemy,
            ref bool __result)
        {
            if (__result || _inReverse || attacker == null || enemy == null)
            {
                return;
            }

            _inReverse = true;
            try
            {
                __result = __instance.IsAtConstantWar(enemy, attacker);
            }
            finally
            {
                _inReverse = false;
            }
        }
    }
}
