using System.Runtime.CompilerServices;
using xTile.Dimensions;

namespace WarpNetworkReimagined;

public class WarpDestination
{
    public GameLocation? Target { get; }
    public StardewValley.Object? Totem { get; }
    public bool IsObeliskWarp => this.obeliskWarpCode is not null;

    public Point? TargetTile { get; }
    public bool IsReturn => this.TargetTile is not null; // Perhaps there should be a more formal way to specify this?

    private readonly string? obeliskWarpCode;

    /// <summary>
    ///   A destination for warping.
    /// </summary>
    /// <param name="target">
    /// If known, the target of the warp.  It will only be null if <paramref name="totem"/> is not null
    /// and its destination can't be inferred from the name.</param>
    /// <param name="totem">
    /// If not null, the target is reached via a warp totem in the player's wallet.  Else travel will
    /// be via slow warp or obelisk.
    /// </param>
    /// <param name="obeliskWarpCode">
    /// If not null, <paramref name="totem"/> will be null and travel should be accomplished by running
    /// <code>who.currentLocation.performAction(text, who, new Location((int) tileLocation.X, (int) tileLocation.Y)</code>
    /// on the text.
    /// If null and <paramref name="totem"/> is null, then travel should be accomplished via slow-warp.
    /// </param>
    public WarpDestination(GameLocation? target, StardewValley.Object? totem, string? obeliskWarpCode, Point? targetTile)
    {
        this.Target = target;
        this.Totem = totem;
        this.obeliskWarpCode = obeliskWarpCode;
        this.TargetTile = targetTile;
    }

    public string ButtonTitle
    {
        get
        {
            if (this.Target is null)
                return IF($"{this.Totem!.DisplayName} ({this.Totem.Stack})");
            if (this.TargetTile is not null)
                return LF($"Return to {LocationDisplayName(this.Target)}");
            if (this.IsObeliskWarp)
                return LF($"{LocationDisplayName(this.Target)} via obelisk");
            if (this.Totem is null)
                return LF($"{LocationDisplayName(this.Target)} via slow-warp");

            return LF($"{LocationDisplayName(this.Target)} via totem ({this.Totem.Stack})");
        }
    }

    public static List<WarpDestination> GetDestinationsForMenu()
    {
        List<WarpDestination> destinations = new();

        List<string> obeliskLocationNames = new();
        var returnTarget = ModEntry.Instance.Return.ReturnDestination;
        if (ModEntry.Instance.Marionberry.HasReturn && returnTarget.Target is not null)
        {
            destinations.Add(returnTarget);
        }

        if (ModEntry.Instance.Marionberry.HasObeliskIntegration)
        {
            // This is pretty much a fallback, in case the user hasn't set a warp spot for the farm.
            var frontDoorSpot = Utility.getHomeOfFarmer(Game1.player).getFrontDoorSpot();
            obeliskLocationNames.Add(Game1.getFarm().Name);
            destinations.Add(new WarpDestination(
                    Game1.getFarm(),
                    null,
                    IF($"ObeliskWarp Farm {frontDoorSpot.X} {frontDoorSpot.Y} false"),
                    null)
                );
            foreach (var building in Game1.getFarm().buildings)
            {
                if (ModEntry.Instance.Resolver.TryGetObeliskTarget(building, out var destination, out string? defaultAction) && !obeliskLocationNames.Contains(destination.Name))
                {
                    destinations.Add(new WarpDestination(destination, null, defaultAction, null));
                    obeliskLocationNames.Add(destination.Name);
                }
            }
        }

        foreach (var location in ModEntry.Instance.SlowWarpDestinations)
        {
            if (!obeliskLocationNames.Contains(location.Name))
            {
                destinations.Add(new WarpDestination(location, null, null, null));
            }
        }

        ModEntry.Instance.WriteToLog(IF($"obelisk location names:\n{string.Join("\n", obeliskLocationNames)}"), LogLevel.Warn, false);

        foreach (var totem in ModEntry.Instance.TotemInventory.GetTotemInventory())
        {
            var inferredLocation = ModEntry.Instance.Resolver.TryGetLocationForTotem(totem);
            ModEntry.Instance.LogWarning($"Inferred location name of {totem.QualifiedItemId} ({totem.Name}) is {inferredLocation?.Name}");

            // Add the totem as a way to get to the destination unless there is already an obelisk method.
            if (!obeliskLocationNames.Any(o => o == inferredLocation?.Name))
            {
                destinations.Add(new WarpDestination(inferredLocation, totem, null, null));
            }
        }

        int destinationComparer(WarpDestination lhs, WarpDestination rhs)
        {
            if (lhs.Target is null || rhs.Target is null)
            {
                // Unknown totems go first.
                if (rhs.Target is not null)
                {
                    return -1;
                }
                if (lhs.Target is not null)
                {
                    return 1;
                }

                // totem must be non-null because target is null.
                return string.Compare(lhs.Totem!.DisplayName, rhs.Totem!.DisplayName, StringComparison.CurrentCulture);
            }

            string lhsSortString = lhs.Target is Farm ? "" /* alphabetically first */ : LocationDisplayName(lhs.Target);
            string rhsSortString = rhs.Target is Farm ? "" /* alphabetically first */ : LocationDisplayName(rhs.Target);
            int locationComparisonResult = string.Compare(lhsSortString, rhsSortString, StringComparison.CurrentCulture);
            if (locationComparisonResult != 0)
            {
                return locationComparisonResult;
            }

            // The only way we get here is for cases where we have both a totem and a slow-warp way to reach a
            // destination, we'll put the slow-warp case first.  (That is, exactlyl one of lhs and rhs must have
            // a non-null totem value).
            return lhs.Totem is null ? -1 : 1;
        }
        destinations.Sort(destinationComparer);

        return destinations;
    }

    /// <summary>
    ///   The location where you warp to on Ginger Island has a display name of "IslandSouth" rather than a
    /// proper translated name.
    /// </summary>
    private static string LocationDisplayName(GameLocation location)
        => location.Name == "IslandSouth" ? L("Ginger Island") : location.DisplayName;


    public void DoWarp()
    {
        if (Utility.isFestivalDay() && Game1.whereIsTodaysFest == this.Target?.Name &&
            Game1.timeOfDay < Utility.getStartTimeOfFestival())
        {
            Game1.addHUDMessage(new HUDMessage(L("You can't warp there now - today's festival is being set up.}")));
            return;
        }

        if (this.TargetTile is not null)
        {
            ModEntry.Instance.Return.DoWarp();
            return;
        }

        if (ModEntry.Instance.Marionberry.HasReturn)
        {
            ModEntry.Instance.Return.SetReturnPoint();
        }

        if (this.Totem is not null)
        {
            ModEntry.Instance.TotemInventory.ReduceCount(this.Totem);
            this.Totem.performUseAction(Game1.currentLocation);
        }
        else if (this.obeliskWarpCode is not null)
        {
            var location = new Location((int)Game1.player.Tile.X, (int)Game1.player.Tile.Y);
            Game1.player.currentLocation.performAction(this.obeliskWarpCode, Game1.player, location);
            // ^ That returns a bool - maybe we could log it?  not sure that'd be really helpful diagnostic.
        }
        else if (this.Target is not null) { // This condition should be guaranteed true, but this lets the static analysis know.
            int numMinutesToPass = 10 * (Game1.IsMultiplayer
                ? 0 :  ModEntry.Instance.Marionberry.HasFasterWarpPower ? ModEntry.Config.FastWarpTimeCost : ModEntry.Config.SlowWarpTimeCost);
            int? newTime = null;
            if (numMinutesToPass > 0)
            {
                newTime = Utility.ModifyTime(Game1.timeOfDay, numMinutesToPass);
                if (newTime > 2600)
                {
                    Game1.addHUDMessage(new HUDMessage(L("It's too late to use the marionberry slow-warp now")));
                    return;
                }
            }

            ModEntry.Instance.SlowWarp.WarpFarmer(this.Target, newTime);
        }
    }
}
