using System.Collections.Generic;

using HarmonyLib;

namespace PauseTheMonkeys.Patches;

[HarmonyPatch]
static class deltaTimeTranspiler
{
    [HarmonyPatch(typeof(diaryController), nameof(diaryController.processQueue))]
    [HarmonyPatch(typeof(BrowserController), nameof(BrowserController.Update))]
    [HarmonyPatch(typeof(MusicController), nameof(MusicController.checkMusic))]
    [HarmonyPatch(typeof(installAppInterface), nameof(installAppInterface.Update))]
    [HarmonyPatch(typeof(clickFood), nameof(clickFood.OnMouseOver))]
    [HarmonyPatch(typeof(notificationInterface), nameof(notificationInterface.updateEMailStatus))]
    static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var from = AccessTools.Field(typeof(myTime), nameof(myTime.deltaTime));
        var to = AccessTools.Field(typeof(myTime), nameof(myTime.unscaledDeltaTime));

        return new CodeMatcher(instructions)
            .MatchForward(useEnd: false, new CodeMatch(instruction => instruction.LoadsField(from)))
            .ThrowIfInvalid("Could not find myTime.deltaTime")
            .SetOperandAndAdvance(to)
            .InstructionEnumeration();
    }
}