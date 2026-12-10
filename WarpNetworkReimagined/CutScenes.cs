using StardewValley.GameData.Characters;

namespace WarpNetworkReimagined;

public class CutScenes : ModLet
{
    private const string IntroCutScene = "WarpNetworkReimagined.NorvinIntro";
    private const string GeorgeVisit1 = "WarpNetworkReimagined.GeorgeVisit1";

    public bool HasPlayerSeenIntroEvent => Game1.player.eventsSeen.Contains(CutScenes.IntroCutScene);

    public override void Entry(ModEntry mod)
    {
        base.Entry(mod);

        mod.Helper.Events.Content.AssetRequested += this.OnAssetRequested;
        mod.Helper.Events.GameLoop.UpdateTicked += this.OnUpdateTicked;
    }

    private void OnUpdateTicked(object? sender, EventArgs e)
    {
        if (Game1.currentLocation?.Name == "Mountain" && !Game1.eventUp && Game1.player.Tile.X >= 77 && Game1.player.Tile.X <= 89 && Game1.player.Tile.Y >= 17 && Game1.player.Tile.Y <= 18
            && !this.HasPlayerSeenIntroEvent)
        {
            string eventText = Game1.content.Load<Dictionary<string, string>>("Data\\Events\\Mountain")[CutScenes.IntroCutScene];
            Game1.currentLocation.startEvent(new Event(eventText, IF($@"Data\Events\Mountain\{CutScenes.IntroCutScene}"), CutScenes.IntroCutScene));
        }
    }

    private void OnAssetRequested(object? sender, AssetRequestedEventArgs e)
    {
        if (e.NameWithoutLocale.IsEquivalentTo("Data/Events/Mountain"))
        {
            e.Edit(editor =>
            {
                var data = editor.AsDictionary<string, string>().Data;

                data[CutScenes.IntroCutScene] = SdvEvent(@$"distantBanjo
82 22
farmer 79 14 1

skippable

move farmer 0 6 2

{WarpShop.EventCommands.NorvinWarpIn}
move farmer 2 0 1
move farmer 0 2 1
{WarpShop.EventCommands.NorvinSay} ""Hey you!  You gotta pay the toll to cross the bridge!""
move farmer 0 4 1
move farmer 4 0 0
pause 2000
faceDirection farmer 1
viewport move 16 0 1000
pause 250
{WarpShop.EventCommands.NorvinFaceDirection} 1
pause 2000
viewport move -32 0 500
pause 1500
faceDirection farmer 0
pause 250
{WarpShop.EventCommands.NorvinFaceDirection} 2

pause 2500
{WarpShop.EventCommands.NorvinSay} ""Well...  You still gotta pay the toll.""
pause 3000

pause 1000
emote farmer 36
pause 500
move farmer -4 0 3

{WarpShop.EventCommands.NorvinSay} ""Okay be that way.  Can't cross the bridge until you pay up!""
move farmer 0 -4 0
{WarpShop.EventCommands.NorvinWarpOut}
pause 500
faceDirection farmer 1
pause 3
move farmer 0 -1 1
pause 1
move farmer 0 4 0
{WarpShop.EventCommands.NorvinWarpIn}
faceDirection farmer 2
emote farmer 16
pause 500
move farmer 0 1 1
move farmer 1 0 1

{WarpShop.EventCommands.NorvinSay} ""Gonna pay that toll?""
pause 2000
move farmer -1 0 1
{WarpShop.EventCommands.NorvinSay} ""..guess not..""
move farmer 0 -4 0
{WarpShop.EventCommands.NorvinWarpOut}
emote farmer 16
faceDirection farmer 1
pause 2000

move farmer 0 4 0
move farmer 1 0 1

{WarpShop.EventCommands.NorvinWarpIn}
pause 700
{WarpShop.EventCommands.NorvinSay} ""look, you...""
pause 2000
emote farmer 8
pause 2000

speak Norvin ""How'd I get here? I live under the bridge. Crawl out when someone comes by.""
pause 500
emote farmer 12
pause 600
speak Norvin ""What? Trolls live under bridges. That's what the books say, so it must be true.""
pause 500
-- Player swishes weapon
emote farmer 12

speak Norvin ""Okay, okay! Fine. Don't tell the other trolls I told you, but...""
speak Norvin ""I actually live in a condo in South Zuzu.""
speak Norvin ""Sure, rent's cheap under the bridge, but you can't get cable.""
speak Norvin ""I just warp in when someone gets close.""
speak Norvin ""Anyway — about that toll.""
pause 500

emote farmer 8
pause 1000

speak Norvin ""How do I do it?""
speak Norvin ""hmm...""
-- lightbulb emote of some kind?
speak Norvin ""You’re wanting some of this warp action...""
speak Norvin ""I got a teleporter I could part with. Base model’s cheap, and upgradeable.""
speak Norvin ""I’ll make you a good deal on it...""
pause 2000

end fade
");
            });
        }

        else if (e.NameWithoutLocale.IsEquivalentTo("Data/Events/Town"))
        {
            e.Edit(editor =>
            {
                var data = editor.AsDictionary<string, string>().Data;
                //   "{CutScenes.GeorgeVisit1}/w sunny/t 900 1400/Season spring summer fall/e {CutScenes.IntroCutScene}/f Evelyn 500 George 500"
                data[IF($"{CutScenes.GeorgeVisit1}/w sunny/t 900 1400/e {CutScenes.IntroCutScene}/f Evelyn 500 George 500/z winter")] =
                    SdvEvent($@"spring_day_ambient
45 62
farmer 40 60 1 George 51 60 2 Evelyn 50 60 1 Lewis 42 57 0 Gus 42 72 3 Jodi 40 72 1 Linus -1000 0 0 Robin -1000 0 0 Alex -1000 0 0 Sebastian -1000 0 1

skippable
move farmer 7 0 1 true
pause 500a
speak George ""I'm missing one of my favorite shows you know.$3""
speak Evelyn ""It's a rerun dear.  Besides, the sun will do you good.""
speak George ""I'm in the shade.""
speak Evelyn ""Well the Doctor says you shouldn't get too much sun.#The fresh air will be good for you.""
speak George ""Bah. Air is air. Maybe if I could actually go somewhere I'd get some benefit, but just parking here just sours my mood.""
pause 1000
move Evelyn -1 0 3
speak Evelyn ""@! So nice to see you!$1""

-- ... emote
emote farmer 40
pause 1500

speak Evelyn ""Oh that's so kind of you to offer to walk with George! I'm sure he will enjoy it.""

pause 500
-- angry emote
emote George 12
animate George false true 400 0 20
pause 1500
-- smile emote
emote George 32
stopAnimation George
pause 1500

speak George ""Well, it'd be nice to go up by the community center...$1""

fade
viewport -1000 -1000
warp George 53 25 true
warp farmer 52 25 true
faceDirection George 0
faceDirection farmer 0
viewport 53 25 true
pause 2000

speak George ""We used to have dances back in the day. I can't dance now.$2""
pause 1500
faceDirection George 3
faceDirection farmer 1
speak George ""Say, how about we go up to the mountain, it sure would be nice to see that house Robin built for her family...""
pause 500
-- exclamation
emote farmer 16
pause 1000
speak George ""We can make it!  You're young and strong and I can help push.$1""
faceDirection farmer 1
faceDirection George 1
move farmer 5 0 1 George 5 0 1
fade

viewport -1000 -1000
changeLocation Mountain
viewport -1000 -1000

warp George 16 33
faceDirection George 0
warp farmer 16 34
faceDirection farmer 0
warp Linus 28 9
faceDirection Linus 1
viewport George clamp true fade true
fade false

pause 700
speak George ""Sure is a nice house Robin built.  She works hard.  I respect that.  You should too.""
pause 1000
speak George ""Can we carry on to the north side of the lake? The air is so refreshing up here.$1""
pause 1000
fade
viewport -1000 -1000

warp George 41 25
faceDirection George 0
warp farmer 41 26
faceDirection farmer 0
warp Robin 34 29
faceDirection Robin 1

viewport George clamp true fade true
fade false
-- ERROR! The farmer does not move here
move farmer 0 -5 0 George 0 -5 0 Robin 5 0 1
textAboveHead George ""I used to walk this way to work in the quarry.""
move farmer 0 -10 0 George 0 -10 0 true
faceDirection Robin 0
pause 500
jump Robin
-- exclamation
emote Robin 16
speed Robin 7
move Robin -15 0 3 true
fade
viewport -1000 -1000
waitForAllStationary

warp George 71 14
faceDirection George 2
warp farmer 70 14
faceDirection farmer 2

viewport player clamp true unfreeze
fade false
pause 700
speak George ""It's a nice lake.""
-- heart
emote farmer 20
animate George false true 400 0 20
pause 1500
stopAnimation George
speak George ""Hey look over there! A big fish just jumped!""
-- question mark
emote farmer 8

faceDirection George 1
speed George 6
advancedmove George false 9 0  0 10  1 0  0 1  5 0  4 1
pause 200
faceDirection farmer 1
emote farmer 16 true
pause 200
jump farmer
pause 200
speed farmer 6
move farmer 5 0 2
WarpNet2_NorvinWarpIn
speed farmer 6
move farmer 5 0 2
WarpNet2_NorvinSay ""Hold it! Pay the Toll!""
speed farmer 6
move farmer 0 10 1
move farmer 1 0 2
move farmer 0 2 1
move farmer 2 0 1

speak George ""Ha! Still at it??!""
speak Norvin ""Yep. Pay the toll.""
speak George ""I never paid your 'toll' and I never will.$3""
speak Norvin ""Deadbeat.""
speak George ""I'm a working man standing up for his rights!""
speak George ""And here you are, shaking down people trying to make an honest living!""
speak Norvin ""I'm just the toll collector, I don't make the rules.""
speak George ""And a lazy one too! Back in my day a troll would jump out of that booth and try to eat somebody for not paying the toll.""
speak Norvin ""The legal department says we can't eat people anymore.""
speak George ""Bah. Lawyers ruin everything.""
fade

viewport -1000 -1000
warp Alex 81 20
warp Robin 78 16
faceDirection Robin 2
warp Sebastian 69 20
viewport player clamp true
fade false
faceDirection farmer 0
move Alex 0 6 1
animate Sebastian false true 110 16 17 18 19 20 21 21 21 21 21 21 21 21 22 23 16 16 16 16 16 16 16 16 16 16 16 16 16 16 16 16 16 16

faceDirection farmer 3
speak Alex ""So he tricked you into pushing him up here, eh?""
pause 500
-- dots
emote farmer 40
pause 750
speak Alex ""Yeah.  He got me last year.$2""
speak Alex ""He told me it'd be a good quad workout.""
pause 2500
textAboveHead Alex ""GRAMPS!""
pause 500
faceDirection George 3
pause 500
speak George ""What? I'm having a conversation here!""
speak Alex ""Gramps, Granny wants me to take you home.""
pause 500
emote George 12
speak Norvin ""Ha! Cya George!""
speed George 2
move George -5 0 0 true
pause 500
waitForAllStationary
speed George 2
speed Alex 2
move George 0 -6 0 Alex 0 -6 0 true
pause 200
WarpNet2_NorvinSay ""Hey Kid! You owe me toll money!""
faceDirection farmer 0
pause 500
textAboveHead Alex ""Nice try.""
pause 1000
end fade
");

            });
        }
        else if (e.NameWithoutLocale.IsEquivalentTo("Data/Characters"))
        {
            e.Edit(editor =>
            {
                var data = editor.AsDictionary<string, CharacterData>().Data;
                data[I("Norvin")] = new CharacterData()
                {
                    DisplayName = L("Norvin"),
                    CanReceiveGifts = false,
                    CanSocialize = I("FALSE"),
                    PerfectionScore = false,
                    CanGreetNearbyCharacters = false,

                    // Without this, Norvin gets drawn at the center of town.  Surely there's a magic flag I should
                    // be setting to fix that, but I can't find it.
                    HomeRegion = I("Other"), // <- ditto
                    // actually does the job in a hacky and lame way:
                    Home =
                    [
                        new CharacterHomeData() { Location = I("ArchaeologyHouse"), Tile = new Point(-1000, -1000) }
                    ]
                };
            });
        }
        else if (e.NameWithoutLocale.IsEquivalentTo($"Portraits/Norvin"))
        {
            e.LoadFromModFile<Texture2D>("assets/norvin-portrait.png", AssetLoadPriority.Medium);
        }
    }
}
