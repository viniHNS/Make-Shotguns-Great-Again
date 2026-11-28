using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace makeshotgunsgreatagain;

// The BCM GUNFIGHTER Mod 0 stock is a clone of the High Standard M4SS, and WTT adds it to every slot that takes
// the M4SS. Items that list the M4SS in their ConflictingItems know nothing about the clone, so it could be mounted
// together with them: the Hera CQR grip/buttstock, the ADAR wooden stock, or the mini stocks WTT-ContentBackport
// puts in a second slot of the buffer tubes (two stocks on the GEN-12 at once).
// The client refuses a mod when either item lists the other, so listing them on the clone is enough.
// Runs at PostLoad so the items of every other mod already exist, whatever their load order.
[Injectable(TypePriority = OnLoadOrder.PostLoad + 2)]
public class ClonedStockConflicts(
    TemplateTable templateTable,
    ISptLogger<ClonedStockConflicts> logger
) : IOnLoad
{
    // Clone -> the game item it was cloned from.
    private static readonly (MongoId Clone, MongoId Source)[] ClonedStocks =
    [
        (new("5ea40da664d336517d40e641"), new("55d4ae6c4bdc2d8b2f8b456e")), // BCM GUNFIGHTER Mod 0 <- M4SS
    ];

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        foreach (var (cloneId, sourceId) in ClonedStocks)
        {
            if (!templateTable.Items.TryGetValue(cloneId, out var clone) || clone.Properties == null)
            {
                continue;
            }

            // A new set instead of editing the old one, which the cloned item may share.
            var conflicts = new HashSet<MongoId>(clone.Properties.ConflictingItems ?? []);
            var before = conflicts.Count;
            foreach (var (id, item) in templateTable.Items)
            {
                if (id != cloneId && item.Properties?.ConflictingItems?.Contains(sourceId) == true)
                {
                    conflicts.Add(id);
                }
            }

            clone.Properties.ConflictingItems = conflicts;
            if (ModConfig.Current.EnableDebugLogs)
            {
                logger.Info($"[MSGA] Stock {cloneId}: {conflicts.Count - before} conflicting item(s) taken from {sourceId}.");
            }
        }

        return Task.CompletedTask;
    }
}
