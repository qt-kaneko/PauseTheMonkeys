using BepInEx;
using BepInEx.Logging;

using HarmonyLib;

namespace PauseTheMonkeys;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
class Plugin : BaseUnityPlugin
{
    public static new ManualLogSource Logger = default!;

    Harmony? _harmony;

    void Awake()
    {
        Logger = base.Logger;
        Logger.LogInfo("Loaded");

        _harmony = Harmony.CreateAndPatchAll(typeof(Plugin).Assembly);
    }

    void OnDestroy()
    {
        _harmony?.UnpatchSelf();
    }

    public static bool TimeShouldRun(main main)
    {
        return
            main.endingDay ||
            main.isInitFromSaving ||
            main.fridgeControllerComponent.isBuying ||
            main.worksControllerComponent.isWorking ||
            main.sleepControllerComponent.mode == "sleeping" ||
            main.winManager.getForegroundApp() is AppController { type: "MonitorCameras" or "2048" } app && app.isVisible();
    }
}
