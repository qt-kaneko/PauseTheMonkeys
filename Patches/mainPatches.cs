using HarmonyLib;

using UnityEngine;

namespace PauseTheMonkeys.Patches;

[HarmonyPatch(typeof(main))]
static class mainPatches
{
    [HarmonyPatch(nameof(main.checkSpeed)), HarmonyPostfix]
    static void checkSpeedPostfix(main __instance)
    {
        if (__instance.phoneControllerComponent.conversationActive ||
            __instance.chatControllerComponent.actives > 0)
        {
            return;
        }

        var foregroundApp = main.winManager.getForegroundApp() as AppController;

        if (main.getObject("fridgeOrderFoodFastfood").activeInHierarchy ||
            main.getObject("fridgeOrderFoodFastfoodTutorial").activeInHierarchy ||
            main.getObject("fridgeOrderFoodMarket").activeInHierarchy ||
            main.getObject("bedOptions").activeInHierarchy ||
            main.getObject("workInfo").activeInHierarchy ||
            (__instance.camDirection == "left" && foregroundApp is { type: not "MonitorCameras" } && foregroundApp.isVisible()))
        {
            Time.timeScale = 0;
        }
    }
}