using HarmonyLib;

namespace PauseTheMonkeys.Patches;

[HarmonyPatch(typeof(HealthController))]
static class HealthControllerPatches
{
    [HarmonyPatch(nameof(HealthController.checkHealth)), HarmonyPrefix]
    static bool checkHealthPrefix(HealthController __instance)
    {
        if (!Plugin.TimeShouldRun(main.@object))
        {
            // cuentaMultiplicador is restored by checkHealth afterwards
            __instance.cuentaMultiplicador = 0;
        }

        return true;
    }
}