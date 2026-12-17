using System.Reflection;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers.Items;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using Range = SemanticVersioning.Range;

namespace makeshotgunsgreatagain;

public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.vinihns.makeshotgunsgreatagain";
    public string Name { get; init; } = "Make Shotguns Great Again";
    public string Author { get; init; } = "ViniHNS";
    public SemanticVersioning.Version Version { get; init; } = new("1.23.0");
    public Range SptVersion { get; init; } = new("~4.1.6");
    public string License { get; init; } = "MIT";
    public bool HasPrepatcher { get; init; } = false;

    public Dictionary<string, Range>? ModDependencies { get; init; } = new()
    {
        { "com.wtt.commonlib", new Range("~3.0.6") },
        { "com.vinihns.lotsofammo", new Range("~2.0.1") }
    };

    public string? Url { get; init; } = "https://github.com/viniHNS/Make-Shotguns-Great-Again";
    public List<string>? Contributors { get; init; }
    public List<string>? Incompatibilities { get; init; }
}

// WTTServerCommonLib runs at Preload and WTTServerCommonLibPostSptLoad at PostLoad.
// Custom items must exist before profiles load (SaveCallbacks), so this runs right after WTT's core.
[Injectable(TypePriority = OnLoadOrder.Preload + 2)]
public class Mod(
    WTTServerCommonLib.WTTServerCommonLib wttCommon,
    TemplateTable templateTable,
    BotTable botTable,
    ItemHelper itemHelper,
    ModHelper modHelper,
    ISptLogger<Mod> logger
) : IOnLoad
{
    private const string FRAG12_TPL = "699358094978fa2d65f4dcf3";
    private const string DRAGON_BREATH_TPL = "698924bf6dcd41ac313f5921";

    private const string MOSSBERG_590A1_TPL = "5e870397991fd70db46995c8";

    private const string SAIGA_12K_TPL = "576165642459773c7a400233";
    private const string SAIGA_12K_FULLATO_TPL = "674fe9a75e51f1c47c04ec23";
    private const string BENELLI_M3_TPL = "6259b864ebedf17603599e88";
    private const string KS23_TPL = "5e848cc2988a8701445df1e8";
    private const string KS23_WIRE_STOCK_TPL = "5e848dc4e4dbc5266a4ec63d";
    private const string KS23_LEO_ADAPTER_TPL = "6b21e5ee2c93a540a2a71e82";
    private const string KS23_SPRUT_TPL = "6b21e5eef751ccc69cdb63b4";
    private const string MP153_TPL = "56dee2bdd2720bc8328b4567";
    private const string BARRIKADA_SLUG_TPL = "5e85aa1a988a8701445df1f5";

    private const string AA12_GEN1_TPL = "66ffa9b66e19cc902401c5e8";
    private const string AA12_GEN2_TPL = "67124dcfa3541f2a1f0e788b";

    // 342mm and 417mm threaded barrels
    private static readonly string[] AA12_THREADED_BARREL_TPLS = ["670fd03dc424cf758f006946", "670fd0a8d8d4eae4790c8187"];

    // ME Cylinder muzzle adapter, Remington Tactical Choke, SilencerCo Salvo 12 choke adapter
    private static readonly string[] AA12_EXTRA_MUZZLE_TPLS =
    [
        "5c0111ab0db834001966914d", "560838c94bdc2d77798b4569", "5b363dea5acfc4771e1c5e7e",
    ];


    private const string MP155_ULTIMA_HANDGUARD_TPL = "606ee5c81246154cad35d65e";
    private const string SPRM_RAIL_MOUNT_TPL = "55d48a634bdc2d8b2f8b456a";
    private const string KOMZ_RUSAK_TPL = "65f05b9d39dab9e9ec049cfd";
    private const string ETMI_019_RAIL_TPL = "5dfe14f30b92095fd441edaf";

    // IDs for special case weapons
    private const string MP43_TPL = "5580223e4bdc2d1c128b457f";
    private const string MP43_SAWED_OFF_TPL = "64748cb8de82c85eaf0a273a";
    private const string MP43_SAWED_OFF_BARREL_TPL = "64748d02d1c009260702b526";
    private const string TRIPLE_CROWN_TPL = "f68e9b5e505b6ac446e28fbb"; // Chiappa Triple Crown: MP43 clone with three chambers
    private const string MTS_255_CYLINDER_TPL = "60dc519adf4c47305f6d410d";
    private const string MTS_255_TPL = "60db29ce99594040e04c4a27";



    private static readonly List<string> NEW_CARTRIDGE_IDS =
    [
        "6911031c1e9fa1008ce6e1aa", "69111bf76c4be2b06bd0745c", "69111d386d6226b577e619b1", "69111e8fab39296e6f0f310a", "6911202ab8757755a4d62f3c", "698924bf6dcd41ac313f5921"
    ];

    private static readonly List<string> NEW_545_BUCK_AMMO_IDS =
    [
        "6995e5f38ebb130aec79e509"
    ];

    // The mod's rounds, by caliber, for the ammoStackSizes option in config.json.
    private static readonly List<string> STACK_12GA_AMMO_IDS =
    [
        "6911031c1e9fa1008ce6e1aa", "69111bf76c4be2b06bd0745c", "69111d386d6226b577e619b1", "69111e8fab39296e6f0f310a",
        "6911202ab8757755a4d62f3c", "698924bf6dcd41ac313f5921", "699358094978fa2d65f4dcf3"
    ];

    private static readonly List<string> STACK_410_AMMO_IDS =
    [
        "3ed19bd544854f098ce5c2bb", "36d2e4ec1ac64ab19d477d5b", "6aea74e19d394c03816fd104",
        "ccec315b9227caf97592e926", "225fd87e0b4eadfdee2697b2", "85a2114be976cd2e1cf0ebe7"
    ];

    private static readonly List<string> STACK_700_NITRO_AMMO_IDS =
    [
        "6910e1cbbd20f63a9791742e", "25c870f3b572c2f2db00bfb8", "2469576cb545e234792b3d35", "dcbc76154efbfbc64506f30e"
    ];


    private static readonly List<string> SIGHTS_TO_ADD_IDS = [
      "57ac965c24597706be5f975c",
      "57aca93d2459771f2c7e26db",
      "544a3f024bdc2d1d388b4568",
      "544a3a774bdc2d3a388b4567",
      "5d2dc3e548f035404a1a4798",
      "57adff4f24597737f373b6e6",
      "5c0517910db83400232ffee5",
      "591c4efa86f7741030027726",
      "570fd79bd2720bc7458b4583",
      "570fd6c2d2720bc6458b457f",
      "558022b54bdc2dac148b458d",
      "5c07dd120db834001c39092d",
      "5c0a2cec0db834001b7ce47d",
      "58491f3324597764bc48fa02",
      "584924ec24597768f12ae244",
      "5b30b0dc5acfc400153b7124",
      "6165ac8c290d254f5e6b2f6c",
      "60a23797a37c940de7062d02",
      "5d2da1e948f035477b1ce2ba",
      "5c0505e00db834001b735073",
      "609a63b6e2ff132951242d09",
      "584984812459776a704a82a6",
      "59f9d81586f7744c7506ee62",
      "570fd721d2720bc5458b4596",
      "57ae0171245977343c27bfcf",
      "5dfe6104585a0c3e995c7b82",
      "544a3d0a4bdc2d1b388b4567",
      "5d1b5e94d7ad1a2b865a96b0",
      "609bab8b455afd752b2e6138",
      "58d39d3d86f77445bb794ae7",
      "616554fe50224f204c1da2aa",
      "5c7d55f52e221644f31bff6a",
      "616584766ef05c2ce828ef57",
      "5b3b6dc75acfc47a8773fb1e",
      "615d8d878004cc50514c3233",
      "5b2389515acfc4771e1be0c0",
      "577d128124597739d65d0e56",
      "618b9643526131765025ab35",
      "618bab21526131765025ab3f",
      "5c86592b2e2216000e69e77c",
      "5a37ca54c4a282000d72296a",
      "5d0a29fed7ad1a002769ad08",
      "5c064c400db834001d23f468",
      "58d2664f86f7747fec5834f6",
      "57c69dd424597774c03b7bbc",
      "5b3b99265acfc4704b4a1afb",
      "5aa66a9be5b5b0214e506e89",
      "5aa66c72e5b5b00016327c93",
      "5c1cdd302e221602b3137250",
      "61714b2467085e45ef140b2c",
      "6171407e50224f204c1da3c5",
      "61713cc4d8e3106d9806c109",
      "5b31163c5acfc400153b71cb",
      "5a33b652c4a28232996e407c",
      "5a33b2c9c4a282000c5a9511",
      "59db7eed86f77461f8380365",
      "5a1ead28fcdbcb001912fa9f",
      "5dff77c759400025ea5150cf",
      "626bb8532c923541184624b4",
      "62811f461d5df4475f46a332",
      "63fc449f5bd61c6cf3784a88",
      "6477772ea8a38bb2050ed4db",
      "6478641c19d732620e045e17",
      "64785e7c19d732620e045e15",
      "65392f611406374f82152ba5",
      "653931da5db71d30ab1d6296",
      "655f13e0a246670fb0373245",
      "6567e751a715f85433025998",
      "6761759e7ee06333f108bf86",
      "67641a851b2899700609901a"
    ];
    private const string STANDARD_12G_BUCK = "560d5e524bdc2d25448b4571";
    private const string STANDARD_545_AMMO = "56dff3afd2720bba668b4567";

    private const string SHOTGUN_BASE_CLASS = "5447b6094bdc2dc3278b4567";
    private const string MAGAZINE_BASE_CLASS = "5448bc234bdc2d3c308b4569";
    private const string ASSAULTRIFLE_BASE_CLASS = "5447b5f14bdc2d61278b4567";


    
    public async Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var config = LoadModConfig(assembly);
        _config = config;
        ModConfig.Current = config;

        await wttCommon.CustomItemServiceExtended.CreateCustomItems(assembly);
        await wttCommon.CustomWeaponPresetService.CreateCustomWeaponPresets(assembly, "db/weaponPresets/GlobalPresets");
        await wttCommon.CustomLocaleService.CreateCustomLocales(assembly);
        await wttCommon.CustomAssortSchemeService.CreateCustomAssortSchemes(assembly, "db/weaponPresets/Assorts");
        await wttCommon.CustomAssortSchemeService.CreateCustomAssortSchemes(assembly);
        await wttCommon.CustomBotLoadoutService.CreateCustomBotLoadouts(assembly, "db/weaponPresets/BotLoadouts");
        await wttCommon.CustomHideoutRecipeService.CreateHideoutRecipes(assembly);
        ModifyExistingShotguns();
        ModifyBarrikadaSlug();
        AddNewCartridgesToShotguns();
        AddNew545CartridgesToAssaultRifles();
        ModifyRails();
        ApplyBotAmmoConfig(config);
        ApplyAmmoStackSizes(config.AmmoStackSizes ?? new AmmoStackSizes());
    }

    /// <summary>
    /// Sets the stack size of the mod's rounds from config.json (ammoStackSizes).
    /// Values below 1 keep the round's current stack size.
    /// </summary>
    private void ApplyAmmoStackSizes(AmmoStackSizes stacks)
    {
        var groups = new (string Caliber, int Size, List<string> Ids)[]
        {
            ("12ga", stacks.Shotgun12ga, STACK_12GA_AMMO_IDS),
            (".410", stacks.Shotgun410, STACK_410_AMMO_IDS),
            (".700 Nitro", stacks.Nitro700, STACK_700_NITRO_AMMO_IDS),
            ("5.45x39", stacks.Rifle545x39, NEW_545_BUCK_AMMO_IDS)
        };

        foreach (var (caliber, size, ids) in groups)
        {
            if (size < 1)
            {
                logger.Error($"[MSGA] ammoStackSizes \"{caliber}\" is {size}; it must be 1 or more. Keeping the current stack size.");
                continue;
            }

            int changed = 0;
            foreach (var id in ids)
            {
                if (templateTable.Items.TryGetValue(new MongoId(id), out var ammo) && ammo?.Properties != null)
                {
                    ammo.Properties.StackMaxSize = size;
                    changed++;
                }
                else
                {
                    LogDebug($"[MSGA] Could not find round {id} to set its stack size.");
                }
            }

            LogDebug($"[MSGA] Stack size {size} set on {changed} {caliber} round(s).");
        }
    }

    private ModConfig _config = new();

    /// <summary>
    /// Server log only when config.json has enableDebugLogs; errors are always logged.
    /// </summary>
    private void LogDebug(string message)
    {
        if (_config.EnableDebugLogs)
        {
            logger.Info(message);
        }
    }

    /// <summary>
    /// Reads config/config.json from the mod's install folder. Falls back to
    /// defaults (everything enabled) if the file is missing or malformed.
    /// </summary>
    private ModConfig LoadModConfig(Assembly assembly)
    {
        try
        {
            var pathToMod = modHelper.GetAbsolutePathToModFolder(assembly);
            return modHelper.GetJsonDataFromFile<ModConfig>(pathToMod, "config/config.json") ?? new ModConfig();
        }
        catch (Exception ex)
        {
            logger.Error($"Could not read config/config.json, using default settings. {ex.Message}");
            return new ModConfig();
        }
    }

    /// <summary>
    /// Removes FRAG-12/Dragon's Breath from every bot type's ammo pool when
    /// disabled in config.json.
    /// </summary>
    private void ApplyBotAmmoConfig(ModConfig config)
    {
        LogDebug($"[MSGA] Bot ammo config: FRAG-12={config.EnableBotsUseFrag12}, DragonBreath={config.EnableBotsUseDragonBreath}");

        if (config.EnableBotsUseFrag12 && config.EnableBotsUseDragonBreath) return;

        var frag12Id = new MongoId(FRAG12_TPL);
        var dragonBreathId = new MongoId(DRAGON_BREATH_TPL);
        int frag12Removed = 0;
        int dragonBreathRemoved = 0;

        foreach (var botType in botTable.Types.Values)
        {
            var ammoByCaliber = botType?.BotInventory?.Ammo;
            if (ammoByCaliber == null) continue;

            foreach (var caliberAmmo in ammoByCaliber.Values)
            {
                if (!config.EnableBotsUseFrag12 && caliberAmmo.Remove(frag12Id))
                {
                    frag12Removed++;
                }
                if (!config.EnableBotsUseDragonBreath && caliberAmmo.Remove(dragonBreathId))
                {
                    dragonBreathRemoved++;
                }
            }
        }

        LogDebug($"[MSGA] Bot ammo config applied: removed FRAG-12 from {frag12Removed} caliber pool(s), Dragon's Breath from {dragonBreathRemoved} caliber pool(s).");
    }

    /// <summary>
    /// Finds and modifies the properties of existing shotguns.
    /// </summary>
    private void ModifyExistingShotguns()
    {

        var items = templateTable.Items;

        // --- Modify AA-12 ---
        if (items.TryGetValue(AA12_GEN1_TPL, out var aa12gen1))
        {
            ModifyAa12(aa12gen1);
        }
        else
        {
            LogDebug($"Could not find AA-12 GEN1 ({AA12_GEN1_TPL}) to modify.");
        }

        if (items.TryGetValue(AA12_GEN2_TPL, out var aa12gen2))
        {
            ModifyAa12(aa12gen2);
        }
        else
        {
            LogDebug($"Could not find AA-12 GEN2 ({AA12_GEN2_TPL}) to modify.");
        }

        if (_config.Aa12MuzzleDevices)
        {
            foreach (var barrelId in AA12_THREADED_BARREL_TPLS)
            {
                AddAa12MuzzleDevices(barrelId);
            }
        }

        // --- Modify MTs-255 ---
        if (items.TryGetValue(MTS_255_TPL, out var mts255))
        {
            ModifyMts255(mts255);
        }
        else
        {
            LogDebug($"Could not find MTs-255 ({MTS_255_TPL}) to modify.");
        }

        // --- Modify Saiga-12K ---
        if (items.TryGetValue(SAIGA_12K_TPL, out var saiga12k))
        {
            ModifySaiga12K(saiga12k);
        }
        else
        {
            LogDebug($"Could not find Saiga-12K ({SAIGA_12K_TPL}) to modify.");
        }

        if (items.TryGetValue(SAIGA_12K_FULLATO_TPL, out var saiga12kfullato))
        {
            ModifySaiga12K(saiga12kfullato);
        }
        else
        {
            LogDebug($"Could not find Saiga-12K Full-Auto ({SAIGA_12K_FULLATO_TPL}) to modify.");
        }

        // --- Modify Benelli M3 ---
        if (items.TryGetValue(BENELLI_M3_TPL, out var benelliM3))
        {
            ModifyBenelliM3(benelliM3);
        }
        else
        {
            LogDebug($"Could not find Benelli M3 ({BENELLI_M3_TPL}) to modify.");
        }

        // --- Modify Mossberg 590A1 ---
        if (items.TryGetValue(MOSSBERG_590A1_TPL, out var mossberg590A1))
        {
            ModifyMossberg590A1(mossberg590A1);
        }
        else
        {
            LogDebug($"Could not find Mossberg 590A1 ({MOSSBERG_590A1_TPL}) to modify.");
        }

        // --- Modify MP-153 ---
        if (items.TryGetValue(MP153_TPL, out var mp153))
        {
            ModifyMp153(mp153);
        }
        else
        {
            LogDebug($"Could not find MP-153 ({MP153_TPL}) to modify.");
        }

        // --- Modify KS-23 ---
        if (items.TryGetValue(KS23_TPL, out var ks23) && items.TryGetValue(KS23_WIRE_STOCK_TPL, out var ks23WireStock))
        {
            ModifyKS23(ks23, ks23WireStock);
        }
        else
        {
            LogDebug($"Could not find KS-23 ({KS23_TPL}) or its wire stock ({KS23_WIRE_STOCK_TPL}) to modify.");
        }

        // The SPRM mount and the KOMZ Rusak sit on the same spot of the KS-23 receiver (KS-23M and KS-23S).
        if (items.TryGetValue(SPRM_RAIL_MOUNT_TPL, out var sprmMount) && items.TryGetValue(KOMZ_RUSAK_TPL, out var rusak))
        {
            AddMutualConflict(sprmMount, rusak);
        }
        else
        {
            LogDebug($"Could not find SPRM mount ({SPRM_RAIL_MOUNT_TPL}) or KOMZ Rusak ({KOMZ_RUSAK_TPL}) to make them conflict.");
        }
    }

    /// <summary>
    /// Makes two items refuse to be mounted on the same weapon. New sets, because cloned items may share the old ones.
    /// </summary>
    private static void AddMutualConflict(TemplateItem a, TemplateItem b)
    {
        if (a.Properties == null || b.Properties == null)
        {
            return;
        }

        a.Properties.ConflictingItems = new HashSet<MongoId>(a.Properties.ConflictingItems ?? []) { b.Id };
        b.Properties.ConflictingItems = new HashSet<MongoId>(b.Properties.ConflictingItems ?? []) { a.Id };
    }

    /// <summary>
    /// Raises the Barrikada slug accuracy so it behaves like the mod's 12ga slugs
    /// </summary>
    private void ModifyBarrikadaSlug()
    {
        var items = templateTable.Items;

        if (items.TryGetValue(BARRIKADA_SLUG_TPL, out var barrikada) && barrikada.Properties != null)
        {
            barrikada.Properties.AmmoAccr = 135;
        }
        else
        {
            LogDebug($"Could not find Barrikada slug ({BARRIKADA_SLUG_TPL}) to modify.");
        }
    }

    /// <summary>
    /// Adds the sight list to the ETMI-019 and SPRM rails, keeping whatever
    /// they already accept (tactical devices, sights added by BSG later).
    /// </summary>
    private void ModifyRails()
    {
        var items = templateTable.Items;

        if (items.TryGetValue(ETMI_019_RAIL_TPL, out var etmiRail))
        {
            AddSightsToRail(etmiRail);
        }
        else
        {
            LogDebug($"Could not find ETMI rail ({ETMI_019_RAIL_TPL}) to modify.");
        }

        if (items.TryGetValue(SPRM_RAIL_MOUNT_TPL, out var sprmRail))
        {
            AddSightsToRail(sprmRail);
        }
        else
        {
            LogDebug($"Could not find SPRM rail mount ({SPRM_RAIL_MOUNT_TPL}) to modify.");
        }
    }

    private void AddSightsToRail(TemplateItem rail)
    {
        var filter = rail.Properties?.Slots?.FirstOrDefault()?.Properties?.Filters?.FirstOrDefault()?.Filter;
        if (filter == null)
        {
            LogDebug($"Could not find the scope filter on rail {rail.Id}.");
            return;
        }

        foreach (var id in SIGHTS_TO_ADD_IDS)
        {
            filter.Add(new MongoId(id));
        }
    }

    private void AddNewCartridgesToShotguns()
    {
        if (NEW_CARTRIDGE_IDS.Count == 0)
        {
            LogDebug("No new cartridge IDs were defined. Skipping cartridge addition.");
            return;
        }

        var allItems = templateTable.Items;
        var allItemsList = allItems.Values.ToList();        var shotgunMagazines = FindCompatibleMagazines(allItemsList, STANDARD_12G_BUCK);
        var shotguns = FindCompatibleWeapons(allItemsList, STANDARD_12G_BUCK, SHOTGUN_BASE_CLASS);

        // Add cartridges to magazines
        AddCartridgesToItems(allItems, shotgunMagazines, "Cartridges", NEW_CARTRIDGE_IDS);

        // Add cartridges to shotguns
        AddCartridgesToItems(allItems, shotguns, "Chambers", NEW_CARTRIDGE_IDS);

        // Special cases
        AddCartridgesToSpecialWeapons(allItems);
    }

    private void AddNew545CartridgesToAssaultRifles()
    {
        if (NEW_545_BUCK_AMMO_IDS.Count == 0)
        {
            LogDebug("No new 5.45 cartridge IDs were defined. Skipping addition.");
            return;
        }

        var allItems = templateTable.Items;
        var allItemsList = allItems.Values.ToList();

        var assaultMagazines = FindCompatibleMagazines(allItemsList, STANDARD_545_AMMO);
        var assaultRifles = FindCompatibleWeapons(allItemsList, STANDARD_545_AMMO, ASSAULTRIFLE_BASE_CLASS);

        AddCartridgesToItems(allItems, assaultMagazines, "Cartridges", NEW_545_BUCK_AMMO_IDS);
        AddCartridgesToItems(allItems, assaultRifles, "Chambers", NEW_545_BUCK_AMMO_IDS);
    }

    /// <summary>
    /// Base class nodes (_type "Node") live in the items table alongside real items.
    /// Asking IsOfBaseclass about them is meaningless and logs a warning per node,
    /// so they get filtered out before any base class check.
    /// </summary>
    private static bool IsRealItem(TemplateItem item)
    {
        return string.Equals(item.Type, "Item", StringComparison.OrdinalIgnoreCase);
    }

    private List<string> FindCompatibleMagazines(List<TemplateItem> items, string standardAmmoId)
    {
        var referenceCartridgeId = new MongoId(standardAmmoId);

        return items
            .Where(IsRealItem)
            .Where(item => itemHelper.IsOfBaseclass(item.Id, MAGAZINE_BASE_CLASS))
            .Where(magazine =>
                magazine.Properties?.Cartridges?.FirstOrDefault()?.Properties?.Filters?.FirstOrDefault()?.Filter?.Contains(referenceCartridgeId) == true
            )
            .Select(magazine => magazine.Id.ToString())
            .ToList();
    }

    private List<string> FindCompatibleWeapons(List<TemplateItem> items, string standardAmmoId, string weaponBaseClass)
    {
        var referenceCartridgeId = new MongoId(standardAmmoId);

        return items
            .Where(IsRealItem)
            .Where(item => itemHelper.IsOfBaseclass(item.Id, weaponBaseClass))
            .Where(weapon =>
                weapon.Properties?.Chambers?.FirstOrDefault()?.Properties?.Filters?.FirstOrDefault()?.Filter?.Contains(referenceCartridgeId) == true
            )
            .Select(weapon => weapon.Id.ToString())
            .ToList();
    }

    private void AddCartridgesToItems(IReadOnlyDictionary<MongoId, TemplateItem> itemsDb, List<string> itemIds, string containerType, List<string> newCartridgeIds)
    {
        var newCartridgeMongoIds = newCartridgeIds.Select(id => new MongoId(id));

        foreach (var itemId in itemIds)
        {
            if (!itemsDb.TryGetValue(new MongoId(itemId), out var item)) continue;

            var container = (containerType == "Chambers" ? item.Properties?.Chambers : item.Properties?.Cartridges)?.FirstOrDefault();
            var filter = container?.Properties?.Filters?.FirstOrDefault()?.Filter;

            if (filter != null)
            {
                foreach (var newId in newCartridgeMongoIds)
                {
                    filter.Add(newId);
                }
            }
        }
    }

    private void AddCartridgesToSpecialWeapons(IReadOnlyDictionary<MongoId, TemplateItem> itemsDb)
    {
        var newCartridgeMongoIds = NEW_CARTRIDGE_IDS.Select(id => new MongoId(id));

        // MP43 variants (double barrel) and the Chiappa Triple Crown (three chambers)
        var mp43Ids = new[] { MP43_TPL, MP43_SAWED_OFF_TPL, TRIPLE_CROWN_TPL };
        foreach (var weaponId in mp43Ids)
        {
            if (!itemsDb.TryGetValue(new MongoId(weaponId), out var weapon)) continue;

            // Iterate through every chamber (the generic pass only fills the first one)
            foreach (var chamber in weapon.Properties?.Chambers ?? Enumerable.Empty<Slot>())
            {
                var filter = chamber.Properties?.Filters?.FirstOrDefault()?.Filter;
                if (filter != null)
                {
                    foreach (var newId in newCartridgeMongoIds)
                    {
                        filter.Add(newId);
                    }
                }
            }
        }

        // MTS-255 cylinder (revolver shotgun)
        if (itemsDb.TryGetValue(new MongoId(MTS_255_CYLINDER_TPL), out var cylinder))
        {
            foreach (var chamberSlot in cylinder.Properties?.Slots ?? Enumerable.Empty<Slot>())
            {
                var filter = chamberSlot.Properties?.Filters?.FirstOrDefault()?.Filter;
                if (filter != null)
                {
                    foreach (var newId in newCartridgeMongoIds)
                    {
                        filter.Add(newId);
                    }
                }
            }
        }
    }

    private void ModifyMossberg590A1(TemplateItem mossberg590A1)
    {
        var mountFilter = mossberg590A1.Properties?.Slots?.FirstOrDefault(slot => slot.Name == "mod_mount")?.Properties?.Filters?.FirstOrDefault()?.Filter;
        if (mountFilter != null)
        {
            mountFilter.Add(new MongoId(SPRM_RAIL_MOUNT_TPL));
        }
        else
        {
            LogDebug($"Could not find mod_mount filter on Mossberg 590A1 ({MOSSBERG_590A1_TPL}).");
        }
    }

    private void ModifyMp153(TemplateItem mp153)
    {
        if (mp153.Properties?.Slots == null)
        {
            LogDebug($"MP-153 ({MP153_TPL}) has no slots. Skipping modification.");
            return;
        }

        var magazineFilter = mp153.Properties.Slots.ElementAtOrDefault(2)?.Properties?.Filters?.FirstOrDefault()?.Filter;
        if (magazineFilter != null)
        {
            magazineFilter.Add(new MongoId("6910ffd279b844c344ce9cdf"));
        }

        var handguardFilter = mp153.Properties.Slots.ElementAtOrDefault(1)?.Properties?.Filters?.FirstOrDefault()?.Filter;
        if (handguardFilter != null)
        {
            handguardFilter.Add(new MongoId(MP155_ULTIMA_HANDGUARD_TPL));
        }
    }

    private void ModifyAa12(TemplateItem aa12)
    {
        if (aa12.Properties == null)
        {
            LogDebug($"AA-12 ({aa12.Id}) has no properties. Skipping modification.");
            return;
        }

        aa12.Properties.BFirerate = 450;
        aa12.Properties.RecoilForceUp -= 30;
        aa12.Properties.RecoilForceBack -= 30;
    }

    /// <summary>
    /// AA-12 threaded barrels also take the other 12ga muzzle adapters (aa12MuzzleDevices in config.json).
    /// </summary>
    private void AddAa12MuzzleDevices(string barrelId)
    {
        var items = templateTable.Items;
        var filter = items.TryGetValue(barrelId, out var barrel)
            ? barrel.Properties?.Slots?.FirstOrDefault(slot => slot.Name == "mod_muzzle")?.Properties?.Filters?.FirstOrDefault()
            : null;
        if (filter?.Filter == null)
        {
            LogDebug($"Could not find the mod_muzzle filter on AA-12 barrel ({barrelId}).");
            return;
        }

        // A new set instead of editing the old one, which another item may share. Only items that exist are added.
        var merged = new HashSet<MongoId>(filter.Filter);
        foreach (var id in AA12_EXTRA_MUZZLE_TPLS)
        {
            if (items.ContainsKey(id))
            {
                merged.Add(id);
            }
        }

        filter.Filter = merged;
    }

    private void ModifySaiga12K(TemplateItem saiga12k)
    {
        void AddItemsToSlotFilter(int slotIndex, List<string> itemIds)
        {
            var filter = saiga12k.Properties?.Slots?.ElementAtOrDefault(slotIndex)?.Properties?.Filters?.FirstOrDefault()?.Filter;

            if (filter != null)
            {
                foreach (var id in itemIds)
                {
                    filter.Add(new MongoId(id));
                }
            }
            else
            {
                LogDebug($"Could not find filter for slot index {slotIndex} on {saiga12k.Id}.");
            }
        }

        AddItemsToSlotFilter(1, ["5b800e9286f7747a8b04f3ff", "5b80242286f77429445e0b47", "647dd2b8a12ebf96c3031655", "5c17664f2e2216398b5a7e3c", "5d2c829448f0353a5c7d6674", "5efaf417aeb21837e749c7f2"]);
        AddItemsToSlotFilter(4, ["5d2c772c48f0355d95672c25", "5d2c770c48f0354b4a07c100", "5d2c76ed48f03532f2136169", "5649af884bdc2d1b2b8b4589"]);
        AddItemsToSlotFilter(5, ["5649d9a14bdc2d79388b4580"]);
        AddItemsToSlotFilter(7, ["6910dd763afa5d8fab09b27c"]);
    }

    private void ModifyBenelliM3(TemplateItem benelliM3)
    {
        if (benelliM3.Properties == null)
        {
            LogDebug($"Benelli M3 ({BENELLI_M3_TPL}) has no properties. Skipping modification.");
            return;
        }

        benelliM3.Properties.SingleFireRate = 850;
        benelliM3.Properties.BFirerate = 200;
        benelliM3.Properties.CanQueueSecondShot = true;

        var handguardFilter = benelliM3.Properties.Slots?.ElementAtOrDefault(1)?.Properties?.Filters?.FirstOrDefault()?.Filter;
        if (handguardFilter != null)
        {
            handguardFilter.Add(new MongoId("6910f8984a20c41289074652"));
        }
    }

    private void ModifyMts255(TemplateItem mts255)
    {
        if (mts255.Properties != null)
        {

            mts255.Properties.DoubleActionAccuracyPenalty = 0;

            if (mts255.Properties.Slots == null)
            {
                logger.Error("MTs-255 has no slots. Skipping modification.");
                return;
            }

            var mtsSlots = mts255.Properties.Slots.ToList();
            mtsSlots.Add(CreateSlot("mod_mount", "67041a851b2899700609901b", mts255.Id, [SPRM_RAIL_MOUNT_TPL, ETMI_019_RAIL_TPL]));
            mts255.Properties.Slots = mtsSlots;
        }
    }

    private void ModifyKS23(TemplateItem ks23, TemplateItem ks23WireStock)
    {
        if (ks23.Properties?.Slots == null || ks23WireStock.Properties?.Slots == null)
        {
            logger.Error("Failed to modify KS-23: Properties or Slots list is null.");
            return;
        }

        // Add 6-shell magazine to the magazine slot filter
        var magazineFilter = ks23.Properties.Slots.ElementAtOrDefault(2)?.Properties?.Filters?.FirstOrDefault()?.Filter;
        if (magazineFilter != null)
        {
            magazineFilter.Add(new MongoId("6910ebc01b0a1cfdd5877581"));
        }

        // The KS-23 LEO adapter is added here rather than through addtoModSlots, which would also put it on the M870.
        var stockFilter = ks23.Properties.Slots.FirstOrDefault(s => s.Name == "mod_stock")?.Properties?.Filters?.FirstOrDefault()?.Filter;
        if (stockFilter != null)
        {
            stockFilter.Add(new MongoId(KS23_LEO_ADAPTER_TPL));
        }
        else
        {
            LogDebug("Could not find the KS-23 mod_stock slot to add the LEO adapter.");
        }

        // Create a new list from the existing slots
        var ks23Slots = ks23.Properties.Slots.ToList();
        // Add the new slot to the new list
        ks23Slots.Add(CreateSlot("mod_mount", "665c88a09a8a1cfbe59cd8d2", ks23.Id,
            ["55d48a634bdc2d8b2f8b456a"]));
        // Sprut mount over the magazine tube, on the weapon like the MP-153 (the 3-shell cap conflicts with it).
        ks23Slots.Add(CreateSlot("mod_mount_000", "6b23da36eaec924aa351b820", ks23.Id,
            [KS23_SPRUT_TPL]));
        // Assign the updated list back to the properties
        ks23.Properties.Slots = ks23Slots;

        // Same model as the game's, plus the mod_mount_000 point for the Sprut mount.
        if (ks23.Properties.Prefab != null)
        {
            ks23.Properties.Prefab.Path = "weapon_toz_ks23m_23x75_container.bundle";
        }

        if (ks23WireStock.Properties.Prefab != null)
        {
            ks23WireStock.Properties.Prefab.Path = "ks23stock.bundle";
        }

        var wireStockSlots = ks23WireStock.Properties.Slots.ToList();
        wireStockSlots.Add(CreateSlot("mod_stock", "665b5c811722cdfd0a6e6dd5", ks23WireStock.Id,
            ["5a0c59791526d8dba737bba7"]));
        // Assign the updated list back to the properties
        ks23WireStock.Properties.Slots = wireStockSlots;
    }

    /// <summary>
    /// Creates a new Slot object to be added to an item.
    /// </summary>
    /// <param name="name">The internal name of the slot (e.g., "mod_stock").</param>
    /// <param name="id">The new unique ID for this slot.</param>
    /// <param name="parentId">The ID of the item this slot will belong to.</param>
    /// <param name="filterItems">A list of item TPLs that can be attached to this slot.</param>
    /// <returns>A new Slot object.</returns>
    private Slot CreateSlot(string name, string id, MongoId parentId, List<string> filterItems)
    {
        return new Slot
        {
            Name = name,
            Id = new MongoId(id),
            Parent = parentId,
            Properties = new SlotProperties
            {
                Filters =
                [
                    new SlotFilter
                    {
                        Shift = 0, 
                        // Convert the list of string IDs to a HashSet of MongoId objects
                        Filter = filterItems.Select(itemId => new MongoId(itemId)).ToHashSet()
                    }
                ]
            },
            Required = false,
            MergeSlotWithChildren = false,
            Prototype = new MongoId()
        };
    }
}
