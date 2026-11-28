using System.Text.Json.Serialization;

namespace makeshotgunsgreatagain;

public record ModConfig
{
    [JsonPropertyName("enableBotsUseFrag12")]
    public bool EnableBotsUseFrag12 { get; init; } = true;

    [JsonPropertyName("enableBotsUseDragonBreath")]
    public bool EnableBotsUseDragonBreath { get; init; } = true;

    [JsonPropertyName("enableDebugLogs")]
    public bool EnableDebugLogs { get; init; } = false;

    /// <summary>
    /// AA-12 342mm and 417mm threaded barrels also take the ME Cylinder muzzle adapter, the Remington
    /// Tactical Choke and the SilencerCo Salvo 12 choke adapter.
    /// </summary>
    [JsonPropertyName("aa12MuzzleDevices")]
    public bool Aa12MuzzleDevices { get; init; } = true;

    /// <summary>
    /// Stack size of the mod's own rounds, per caliber. SVM and similar mods match ammo by its
    /// internal name, and the names WTT gives cloned items never match, so they are set here.
    /// </summary>
    [JsonPropertyName("ammoStackSizes")]
    public AmmoStackSizes AmmoStackSizes { get; init; } = new();

    /// <summary>
    /// The config read by the main mod class (Preload + 2); the quest loaders run after it.
    /// </summary>
    public static ModConfig Current { get; set; } = new();
}

public record AmmoStackSizes
{
    [JsonPropertyName("12ga")]
    public int Shotgun12ga { get; init; } = 20;

    [JsonPropertyName(".410")]
    public int Shotgun410 { get; init; } = 20;

    [JsonPropertyName(".700 Nitro")]
    public int Nitro700 { get; init; } = 10;

    [JsonPropertyName("5.45x39")]
    public int Rifle545x39 { get; init; } = 60;
}
