using HarmonyLib;

namespace PauseTheMonkeys.Patches;

[HarmonyPatch(typeof(SleepController))]
static class SleepControllerPatches
{
    struct updateSleepState
    {
        public float SleepLostPerSecond;
    }

    [HarmonyPatch(nameof(SleepController.updateSleep)), HarmonyPrefix]
    static bool updateSleepPrefix(SleepController __instance, out updateSleepState __state)
    {
        __state = new updateSleepState() {
            SleepLostPerSecond = __instance.lostPerSecond,
        };

        if (!Plugin.TimeShouldRun(main.@object))
        {
            __instance.lostPerSecond = 0;
        }

        return true;
    }

    [HarmonyPatch(nameof(SleepController.updateSleep)), HarmonyPostfix]
    static void updateSleepPostfix(SleepController __instance, ref updateSleepState __state)
    {
        __instance.lostPerSecond = __state.SleepLostPerSecond;
    }
}