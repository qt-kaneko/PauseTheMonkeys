using HarmonyLib;

namespace PauseTheMonkeys.Patches;

[HarmonyPatch(typeof(HungerController))]
static class HungerControllerPatches
{
    [HarmonyPatch(nameof(HungerController.updateHunger)), HarmonyPrefix]
    static bool updateHungerPrefix(HungerController __instance)
    {
        if (!Plugin.TimeShouldRun(main.@object))
        {
            // lostPerSecond is restored by updateHunger > changeHungerMode afterwards
            __instance.lostPerSecond = 0;
        }

        return true;
    }
}