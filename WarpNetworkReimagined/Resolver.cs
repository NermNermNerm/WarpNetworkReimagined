using System.Diagnostics.CodeAnalysis;
using StardewValley.Buildings;

namespace WarpNetworkReimagined;

public class Resolver : ModLet
{
    private Dictionary<string, string>? spaceCoreTotemsCache = null;
    private static readonly Regex totemNameRegex = new Regex("^Warp Totem: (?<target>.*)$", RegexOptions.Compiled | RegexOptions.CultureInvariant);
    private static readonly Regex obeliskDefaultActionPattern =
        new Regex(@"^\s*ObeliskWarp\s+(?<destinationLocation>[^\s]+) ", RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);


    public override void Entry(ModEntry mod)
    {
        base.Entry(mod);

        mod.Helper.Events.GameLoop.DayStarted += (sender, args) => this.ClearCache();
    }

    public void ClearCache()
    {
        this.spaceCoreTotemsCache = null;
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

    public GameLocation? TryGetLocationForTotem(StardewValley.Object totem)
    {
        // AFAIK, the base game offers you no reliable way to know where a totem is going to go,
        //  as they're hard-coded.  There's an unreliable way, as the non-translated "Name" property
        //  usually is 'Warp Totem: <location>' where <location> may be the name of the location.
        switch (totem.QualifiedItemId)
        {
            case "(O)688": return Game1.getFarm();
            case "(O)689": return Game1.getLocationFromName("mountain");
            case "(O)690": return Game1.getLocationFromName("beach");
            case "(O)261": return Game1.getLocationFromName("desert");
            case "(O)886": return Game1.getLocationFromName("islandsouth");
        }

        // See if it's a custom totem where the author tagged it with a destination.
        GameLocation? location = null;
        if (totem.modData.TryGetValue("WarpNetworkReimagined.Target", out string targetValue))
        {
            location = Game1.getLocationFromName(targetValue);
            if (location is null)
            {
                ModEntry.Instance.LogErrorOnce($"The mod that inserted {totem.QualifiedItemId} set WarpNetworkReimagined.Target to '{targetValue}', but that doesn't seem to be a location name.");
            }
            else
            {
                return location;
            }
        }

        this.spaceCoreTotemsCache ??= this.GetSpaceCoreWarpInfos();
        this.spaceCoreTotemsCache.TryGetValue(totem.ItemId, out string? locationName);
        if (locationName is not null)
        {
            location = Game1.getLocationFromName(locationName) ?? Game1.getLocationFromName(locationName, isStructure: true);
            if (location is null)
            {
                ModEntry.Instance.LogWarning($"Spacecore totem: {totem.QualifiedItemId} specifies the target location as {locationName}, but that doesn't seem to be a location in the game.");
            }
            else
            {
                return location;
            }
        }

        // Failing that, try and see if the name pattern works.
        Match m = Resolver.totemNameRegex.Match(totem.Name);
        if (m.Success)
        {
            locationName = m.Groups[I("target")].Value;
            location = Game1.getLocationFromName(locationName) ?? Game1.getLocationFromName(locationName, isStructure: true);
        }

        if (location is null)
        {
            ModEntry.Instance.LogWarningOnce($"Can't figure out the target of a warp totem called: {totem.Name}  -- qiid: {totem.QualifiedItemId}");
        }

        return location;
    }

    public bool IsWarpTotem(StardewValley.Item item)
    {
        this.spaceCoreTotemsCache ??= this.GetSpaceCoreWarpInfos();

        return this.spaceCoreTotemsCache.ContainsKey(item.Name)
               || (item.GetContextTags().Contains(I("totem_item"))
                   && item.Name.StartsWith(I("Warp Totem: ")));
    }

    public bool TryGetObeliskTarget(Building possibleObelisk, [NotNullWhen(true)]out GameLocation? destination, [NotNullWhen(true)]out string? defaultAction)
    {
        destination = null;
        defaultAction = null;
        var data = possibleObelisk.GetData();
        defaultAction = data?.DefaultAction;
        if (data is not null && defaultAction is not null)
        {
            defaultAction = TokenParser.ParseText(defaultAction); // I can't imagine how this would do anything for obelisks, but the base game does it for all buildings.
            Match m = Resolver.obeliskDefaultActionPattern.Match(defaultAction);
            if (m.Success)
            {
                string locationName = m.Groups[I("destinationLocation")].Value!;

                GameLocation? targetLocation = Game1.getLocationFromName(locationName);
                if (targetLocation is null)
                {
                    ModEntry.Instance.LogWarning($"Found a building on the farm that looks like an obelisk, '{data.Name}', but it's targeting an unknown location, '{locationName}'.");
                }
                else
                {
                    destination = targetLocation;
                    return true;
                }
            }
            // else it's not an obelisk
        }
        // else it's not an obelisk

        return false;
    }
}
