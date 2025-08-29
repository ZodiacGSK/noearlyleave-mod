using BepInEx;
using HarmonyLib;
using BepInEx.Configuration;
using CSync.Lib;

[BepInPlugin("com.ZodiacGSK.NoEarlyLeave", "No Early Leave", "1.3.0")]
[BepInDependency("com.sigurd.csync", "5.0.1")] 
public class Plugin : BaseUnityPlugin
{
    public static BepInEx.Logging.ManualLogSource MyLogger = null!;

    internal static new NoEarlyLeaveConfig Config = null!;

    private void Awake()
    {
        MyLogger = Logger;
        Config = new NoEarlyLeaveConfig(base.Config);

        var harmony = new Harmony("com.ZodiacGSK.NoEarlyLeave");
        harmony.PatchAll();

        MyLogger.LogInfo("NoEarlyLeave loaded ! 1.3.0");
    }

}

[HarmonyPatch(typeof(StartMatchLever), "PullLever")]
public static class PullLeverPatch
{
    static bool Prefix(StartMatchLever __instance)
    {
        float hour = TimeOfDay.Instance.hour;

        int hour12 = (int)(Plugin.Config.HourCanLeave.Value % 12);
        if (hour12 == 0) hour12 = 12; 
        string ampm = Plugin.Config.HourCanLeave.Value >= 12 ? "PM" : "AM";

        int scrapCollected = StartOfRound.Instance.GetValueOfAllScrap(true, false);   // only what is collected
        int scrapAll = StartOfRound.Instance.GetValueOfAllScrap(false, false);        // all the scraps
        int scrapCollectedNew = StartOfRound.Instance.GetValueOfAllScrap(true, true); // all the collected scraps and NEW
        int scrapAllNew = StartOfRound.Instance.GetValueOfAllScrap(false, true);      // all the scraps and NEW

        bool doesConditionApplyForLevel = !__instance.playersManager.inShipPhase && StartOfRound.Instance.currentLevel.planetHasTime; // check if its in the ship (not in moon) and if planet have a time (like the company that doesnt)
        bool doesTheTimeNotCorrespond = hour < (Plugin.Config.HourCanLeave.Value - Plugin.Config.DefaultBeginningHour.Value) && (Plugin.Config.BlockMode.Value == "TIME_DEPENDANT" || Plugin.Config.BlockMode.Value == "BOTH"); // is it time to leave ? if not does the mode is enabled ? (value-6h=)
        bool doesLastPlayerAliveLeave = (StartOfRound.Instance.connectedPlayersAmount + 1 == 1 || (!Plugin.Config.LastSurvivorEnableEscape.Value || StartOfRound.Instance.livingPlayers > 1)); // check if its in solo, if not check if its enabled and if more than one player is alive
        bool doesDailyQuotaNotMet = (((float)scrapCollectedNew / scrapAllNew) * 100) < Plugin.Config.PercentageAvailableQuota.Value && (Plugin.Config.BlockMode.Value == "QUOTA_DEPENDANT" || Plugin.Config.BlockMode.Value == "BOTH"); // GetValueOfAllScrap(bool onlyScrapCollected = true, bool onlyNewScrap = false)

        if (Plugin.Config.DebugLog.LocalValue)
        {
            Plugin.MyLogger.LogInfo($"Scrap values debug:");
            Plugin.MyLogger.LogInfo($"  Collected scrap value (old+new): {scrapCollected}");
            Plugin.MyLogger.LogInfo($"  Total scrap value (old+new): {scrapAll}");
            Plugin.MyLogger.LogInfo($"  Collected scrap value (new only): {scrapCollectedNew}");
            Plugin.MyLogger.LogInfo($"  Total scrap value (new only): {scrapAllNew}");

            Plugin.MyLogger.LogInfo($"  TimeInGame: {hour}, timeCanLeave: {Plugin.Config.HourCanLeave.Value}, timeleft: {(Plugin.Config.HourCanLeave.Value - Plugin.Config.DefaultBeginningHour.Value) - hour}");
        }


        if (doesConditionApplyForLevel
        && doesLastPlayerAliveLeave && (doesDailyQuotaNotMet || doesTheTimeNotCorrespond))
        {
            string quotaMessage = "";
            if ((Plugin.Config.BlockMode.Value == "QUOTA_DEPENDANT" || Plugin.Config.BlockMode.Value == "BOTH") && ((((float)scrapCollectedNew / scrapAllNew) * 100) < Plugin.Config.PercentageAvailableQuota.Value))
            {
                float needed = ((scrapAllNew / 100f) * Plugin.Config.PercentageAvailableQuota.Value) - scrapCollectedNew;
                quotaMessage = $"gathering {needed}$ more ";
            }

            string timeMessage = "";
            if ((Plugin.Config.BlockMode.Value == "TIME_DEPENDANT" || Plugin.Config.BlockMode.Value == "BOTH") && (hour < (Plugin.Config.HourCanLeave.Value - Plugin.Config.DefaultBeginningHour.Value)))
            {
                timeMessage = $"{hour12}{ampm}";
            }

            string andMessage = (Plugin.Config.BlockMode.Value == "BOTH" && ((hour < (Plugin.Config.HourCanLeave.Value - Plugin.Config.DefaultBeginningHour.Value)) && ((((float)scrapCollectedNew / scrapAllNew) * 100) < Plugin.Config.PercentageAvailableQuota.Value))) ? "and " : "";

            HUDManager.Instance.DisplayTip("Ship Locked", $"You are not allowed to leave before {quotaMessage}{andMessage}{timeMessage}!");

            var method = typeof(StartMatchLever).GetMethod(
                "PullLeverAnim", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance
            );
            object[] parameters = new object[] { false }; 
            method.Invoke(__instance, parameters);

            method = typeof(StartMatchLever).GetMethod("CancelStartGame", 
                  System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            method.Invoke(__instance, null);

            __instance.triggerScript.hoverTip = $"[ Ship locked. ]";
            __instance.triggerScript.interactable = true;

            return false;
        }

        return true; 
    }
}
