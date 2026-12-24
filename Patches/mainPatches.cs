using HarmonyLib;

namespace PauseTheMonkeys.Patches;

[HarmonyPatch(typeof(main))]
static class mainPatches
{
    [HarmonyPatch(nameof(main.clock)), HarmonyPrefix]
    static bool clockPrefix(main __instance)
    {
        return Plugin.TimeShouldRun(__instance);
    }
}