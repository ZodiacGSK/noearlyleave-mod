using BepInEx;
using BepInEx.Configuration;
using CSync.Lib;

public class NoEarlyLeaveConfig : SyncedConfig2<NoEarlyLeaveConfig>
{
    [field: SyncedEntryField]
    public SyncedEntry<string> BlockMode { get; private set; }

    [field: SyncedEntryField]
    public SyncedEntry<int> HourCanLeave { get; private set; }

    [field: SyncedEntryField]
    public SyncedEntry<int> PercentageAvailableQuota { get; private set; }

    [field: SyncedEntryField]
    public SyncedEntry<bool> LastSurvivorEnableEscape { get; private set; }

    [field: SyncedEntryField]
    public SyncedEntry<bool> DebugLog { get; private set; }

    [field: SyncedEntryField]
    public SyncedEntry<int> DefaultBeginningHour { get; private set; }

    public NoEarlyLeaveConfig(ConfigFile cfg) : base("com.ZodiacGSK.NoEarlyLeave")
    {

        var BlockModeEntry = cfg.Bind(
            new ConfigDefinition("General", "BlockMode"),
            "TIME_DEPENDANT",
            new ConfigDescription("The mode the blocking is set on, quota dependant will block the ship if the percentage of available money on the moon is not collected while time dependant will simply block until hour is met. Both enable both mecanics?",
            new AcceptableValueList<string>("DISABLED", "QUOTA_DEPENDANT", "TIME_DEPENDANT", "BOTH"))

        );
        BlockMode = new SyncedEntry<string>(BlockModeEntry);

        var percentageQuotaEntry = cfg.Bind(
            new ConfigDefinition("Quota", "PercentageAvailableQuota"),
            50,
            new ConfigDescription("The percentage of total money on the map that need to be collected (on ship) to escape",
            new AcceptableValueRange<int>(0, 100))
        );
        PercentageAvailableQuota = new SyncedEntry<int>(percentageQuotaEntry);

        var hourEntry = cfg.Bind(
            new ConfigDefinition("Time", "HourCanLeave"),
            20,
            new ConfigDescription("The time after it's allowed to leave (24h format ex: 20 = 8pm)",
            new AcceptableValueRange<int>(0, 24))
        );
        HourCanLeave = new SyncedEntry<int>(hourEntry);

        var lastSurvivorEntry = cfg.Bind(
            new ConfigDefinition("General", "LastSurvivorEnableEscape"),
            true,
            new ConfigDescription("If only one player is alive, can he escape before anyways ?")
        );
        LastSurvivorEnableEscape = new SyncedEntry<bool>(lastSurvivorEntry);

        var DebugLogEntry = cfg.Bind(
            new ConfigDefinition("Debug", "DebugLogs"),
            false,
            new ConfigDescription("Enable the debug logs")
        );
        DebugLog = new SyncedEntry<bool>(DebugLogEntry);

        var DefaultBeginningHourEntry = cfg.Bind(
            new ConfigDefinition("Debug", "DefaultBeginningHour"),
            6,
            new ConfigDescription("The time of the moon when it start. It's HEAVELY recommended to NOT TOUCH IT. This do the math for the conversion of ingame time and actual hour, change it ONLY if you modified when a day start.")
        );
        DefaultBeginningHour = new SyncedEntry<int>(DefaultBeginningHourEntry);

        ConfigManager.Register(this);
    }
}
