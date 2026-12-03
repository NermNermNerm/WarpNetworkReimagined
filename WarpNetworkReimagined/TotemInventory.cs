namespace WarpNetworkReimagined;

public class TotemInventory : ModLet
{
    private const string TotemInventoryKey = "WarpNetworkReimagined.TotemInventory";
    private const char InventoryItemSplitCharacter = '|';
    private const char CountIdSeparator = ' ';
    private Dictionary<string, string>? spaceCoreTotemsCache = null;

    public override void Entry(ModEntry mod)
    {
        base.Entry(mod);

        mod.Helper.Events.Player.InventoryChanged += this.PlayerOnInventoryChanged;
        mod.Helper.Events.GameLoop.DayStarted += (sender, args) => { this.spaceCoreTotemsCache = null; };
    }

    private Dictionary<string,string> GetSpaceCoreWarpInfos()
    {
        Dictionary<string,string> result = new();

        var objExtData = Game1.content.Load<System.Collections.IDictionary>(
            "spacechase0.SpaceCore/ObjectExtensionData");

        if (objExtData is null)
        {
            return result;
        }

        foreach (string objectName in objExtData.Keys)
        {
            object extensionData = objExtData[objectName]!;

            object? totemWarp = extensionData.GetType().GetProperty("TotemWarp")?.GetValue(extensionData);
            if (totemWarp == null)
            {
                continue;
            }

            string? location = (string?)totemWarp.GetType().GetProperty(I("Location"))?.GetValue(totemWarp);
            if (location == null)
            {
                this.LogWarningOnce($"In ObjectExtensionData, '{objectName} says it's a warp totem, but it doesn't specify a location");
            }
            else
            {
                result.Add(objectName, location);
            }
        }

        return result;
    }

    public string? TryGetLocationForTotem(StardewValley.Object totem)
    {
        this.spaceCoreTotemsCache ??= this.GetSpaceCoreWarpInfos();
        this.spaceCoreTotemsCache.TryGetValue(totem.ItemId, out string? locationName);
        return locationName;
    }

    public void CheckPlayerInventoryForTotems()
    {
        this.CheckForTotems(Game1.player.Items);
    }

    private void CheckForTotems(IEnumerable<Item> items)
    {
        List<StardewValley.Object>? updatedTotemCounts = null;

        foreach (var newTotem in items.OfType<StardewValley.Object>().Where(this.IsWarpTotem).ToArray())
        {
            updatedTotemCounts ??= this.GetTotemInventory();

            var existingTotem = updatedTotemCounts.FirstOrDefault(e => e.QualifiedItemId == newTotem.QualifiedItemId);
            if (existingTotem is null)
            {
                var clone = (StardewValley.Object)newTotem.getOne();
                clone.Stack = newTotem.Stack;
                updatedTotemCounts.Add(clone);
            }
            else
            {
                existingTotem.Stack += newTotem.Stack;
            }

            string hudMessageTitle = newTotem.Stack == 1
                ? LF($"Added a {newTotem.DisplayName} to your Marionberry wallet.")
                : LF($"Added {newTotem.Stack} charges of {newTotem.DisplayName} to your Marionberry wallet.");
            Game1.hudMessages.Add(new HUDMessage(hudMessageTitle, timeLeft: 5250) { messageSubject = newTotem });

            Game1.player.removeItemFromInventory(newTotem);
        }

        if (updatedTotemCounts is not null)
        {
            this.SaveTotemInventory(updatedTotemCounts);
        }
    }

    private void PlayerOnInventoryChanged(object? sender, InventoryChangedEventArgs eventArgs)
    {
        if (!this.Mod.Marionberry.HasTotemWallet || !Game1.player.Items.Any(i => i?.QualifiedItemId == Marionberry.MarionberryQiid))
        {
            // Player hasn't got a marionberry or the totem upgrade, so we don't do anything.
            return;
        }

        this.CheckForTotems(eventArgs.Added);
    }

    public List<StardewValley.Object> GetTotemInventory()
    {
        List<StardewValley.Object> newInventory = new();

        bool anyWarnings = false;
        Game1.CustomData.TryGetValue(TotemInventory.TotemInventoryKey, out string? inventoryAsString);
        foreach (string entryPair in (inventoryAsString ?? "").Split(TotemInventory.InventoryItemSplitCharacter,  StringSplitOptions.RemoveEmptyEntries))
        {
            string[] parts = entryPair.Split(CountIdSeparator);

            if (parts.Length != 2 || !int.TryParse(parts[0], out int quantity))
            {
                this.LogError($"The warp totem inventory custom data contained an improperly formatted line, '{entryPair}'.  Skipping it.");
                anyWarnings = true;
            }
            else if (quantity > 0)
            {

                var item = ItemRegistry.Create(parts[1], quantity);
                if (item is StardewValley.Object obj)
                {
                    // Consider: Checking IsWarpTotem
                    newInventory.Add(obj);
                }
                else
                {
                    this.LogError($"The warp totem inventory custom data contained an entry for a kind of warp totem that doesn't exist, '{parts[1]}'.  Skipping it.");
                    anyWarnings = true;
                }
            }
        }

        if (anyWarnings)
        {
            this.SaveTotemInventory(newInventory);
        }

        return newInventory;
    }

    private void SaveTotemInventory(IEnumerable<StardewValley.Object> totems)
    {
        Game1.CustomData[TotemInventory.TotemInventoryKey] = string.Join(
            TotemInventory.InventoryItemSplitCharacter,
            totems.Where(o => o.Stack > 0).Select(o => IF($"{o.Stack}{TotemInventory.CountIdSeparator}{o.QualifiedItemId}"))
        );
    }

    /// <summary>
    ///   This is called to report that the player used one of the totems in the wallet.
    /// </summary>
    /// <param name="totem">The totem that was used.</param>
    public void ReduceCount(StardewValley.Object totem)
    {
        this.LogWarning($"Totem inventory was: {Game1.CustomData[TotemInventory.TotemInventoryKey]}");
        var allTotems = this.GetTotemInventory();

        var item = allTotems.First(t => t.QualifiedItemId == totem.QualifiedItemId);
        if (item.Stack == 0)
        {
            throw new InvalidOperationException(I("Call to ReduceCount on a totem where the reported quantity was zero."));
        }

        --item.Stack;
        this.LogWarning($"Item changed: {item.Name} to stack size: {item.Stack}");

        this.SaveTotemInventory(allTotems);
        this.LogWarning($"Set totem inventory is now: {Game1.CustomData[TotemInventory.TotemInventoryKey]}");
    }

    private bool IsWarpTotem(StardewValley.Object item)
    {
        this.spaceCoreTotemsCache ??= this.GetSpaceCoreWarpInfos();

        return this.spaceCoreTotemsCache.ContainsKey(item.Name)
               || (item.GetContextTags().Contains(I("totem_item"))
                   && item.Name.StartsWith(I("Warp Totem: ")));
    }
}
