using StardewValley.GameData.Characters;

namespace WarpNetworkReimagined;

public class CutScenes : ModLet
{
    private const int DaysBetweenGeorgeEvents = 28;

    private static class SceneIds {
        public const string Intro = "WarpNetworkReimagined.NorvinIntro";
        public const string GeorgeVisitPlayer = "WarpNetworkReimagined.GeorgeVisitPlayer";
        public const string GeorgeVisitLeah = "WarpNetworkReimagined.GeorgeVisitLeah";
        public const string GeorgeVisitSam = "WarpNetworkReimagined.GeorgeVisitSam";
        public const string LewisClaimsCredit = "WarpNetworkReimagined.LewisClaimsCredit";
    }

    private static class ConvoTopicIds
    {
        public const string Intro = "WarpNetworkReimagined.NorvinIntro";
        public const string GeorgeVisitPlayer = "WarpNetworkReimagined.GeorgeVisitPlayer";
        public const string GeorgeVisitLeah = "WarpNetworkReimagined.GeorgeVisitLeah";
        public const string GeorgeVisitSam = "WarpNetworkReimagined.GeorgeVisitSam";
        public const string EvelynThreatensCookies = "WarpNetworkReimagined.EvelynThreatensCookies";

        /// <summary>Used to let the game count the time between Evelyn threatening to make cookies and giving them to Robin.</summary>
        public const string EvelynBakingCookiesTimer = "WarpNetworkReimagined.EvelynBakingCookiesTimer";
        /// <summary>Used to let the game count the time between Robin saying she got the cookies and the cookie tin being returned.</summary>
        public const string NorvinEatingCookiesTimer = "WarpNetworkReimagined.NorvinEatingCookiesTimer";

        public const string RobinGetsCookies = "WarpNetworkReimagined.RobinGetsCookies";
        public const string CookieTinReturned = "WarpNetworkReimagined.CookieTinReturned";
    }

    private static class MailIds
    {
        public const string NorvinReturnsTin = "WarpNetworkReimagined.CookieTinReturned";
    }

    private static class QuestIds
    {
        public const string CaveCarrotForLeah = "WarpNetworkReimagined.CaveCarrotForLeah";
    }

    private static class MailReceivedFlags
    {
        public const string CookingTimer = "WarpNetworkReimagined.CookingTimer";
        public const string EatingTimer = "WarpNetworkReimagined.EatingTimer";
    }

    public bool HasPlayerSeenIntroEvent => Game1.player.eventsSeen.Contains(CutScenes.SceneIds.Intro);

    public override void Entry(ModEntry mod)
    {
        base.Entry(mod);

        mod.Helper.Events.Content.AssetRequested += this.OnAssetRequested;
        mod.Helper.Events.GameLoop.UpdateTicked += this.OnUpdateTicked;
        mod.Helper.Events.GameLoop.DayEnding += this.OnDayEnding;
    }

    public static bool NpcHasSpewedConversationTopic(string npcName, string convoTopic)
    {
        return Game1.player.mailReceived.Contains(IF($"{npcName}_{convoTopic}"));
    }

    private void OnDayEnding(object? sender, DayEndingEventArgs e)
    {
        if (Game1.player.activeDialogueEvents.TryGetValue(ConvoTopicIds.GeorgeVisitPlayer, out int daysLeft) &&
            daysLeft == DaysBetweenGeorgeEvents - 3)
        {
            Game1.player.activeDialogueEvents[ConvoTopicIds.EvelynThreatensCookies] = 56;
        }

        if (Game1.player.activeDialogueEvents.ContainsKey(ConvoTopicIds.EvelynThreatensCookies)
            && NpcHasSpewedConversationTopic("Evelyn", ConvoTopicIds.EvelynThreatensCookies)
            && !Game1.player.mailReceived.Contains(MailReceivedFlags.CookingTimer))
        {
            // We want to wait a few days between the player seeing Evelyn threatening to make cookies and Robin getting them.
            Game1.player.activeDialogueEvents[ConvoTopicIds.EvelynBakingCookiesTimer] = 4;
            Game1.player.mailReceived.Add(MailReceivedFlags.CookingTimer);
        }

        if (Game1.player.activeDialogueEvents.TryGetValue(ConvoTopicIds.EvelynBakingCookiesTimer, out daysLeft) &&
            daysLeft == 1)
        {
            Game1.player.activeDialogueEvents[ConvoTopicIds.RobinGetsCookies] = 28;
        }

        if (Game1.player.activeDialogueEvents.ContainsKey(ConvoTopicIds.RobinGetsCookies)
            && NpcHasSpewedConversationTopic("Robin", ConvoTopicIds.RobinGetsCookies)
            && !Game1.player.mailReceived.Contains(MailReceivedFlags.EatingTimer))
        {
            // We want to wait a few days between the player seeing Evelyn threatening to make cookies and Robin getting them.
            Game1.player.activeDialogueEvents[ConvoTopicIds.NorvinEatingCookiesTimer] = 7;
            Game1.player.mailReceived.Add(MailReceivedFlags.EatingTimer);
        }

        if (Game1.player.activeDialogueEvents.TryGetValue(ConvoTopicIds.NorvinEatingCookiesTimer, out daysLeft) &&
            daysLeft == 1)
        {
            Game1.player.mailForTomorrow.Add(MailIds.NorvinReturnsTin);
            Game1.player.activeDialogueEvents[ConvoTopicIds.CookieTinReturned] = 28;
        }
    }

    private void OnUpdateTicked(object? sender, EventArgs e)
    {
        if (Game1.currentLocation?.Name == "Mountain" && !Game1.eventUp && Game1.player.Tile.X >= 77 && Game1.player.Tile.X <= 89 && Game1.player.Tile.Y >= 17 && Game1.player.Tile.Y <= 18
            && !this.HasPlayerSeenIntroEvent)
        {
            string eventText = Game1.content.Load<Dictionary<string, string>>("Data\\Events\\Mountain")[CutScenes.SceneIds.Intro];
            Game1.currentLocation.startEvent(new Event(eventText, IF($@"Data\Events\Mountain\{CutScenes.SceneIds.Intro}"), CutScenes.SceneIds.Intro));
        }
    }

    private void OnAssetRequested(object? sender, AssetRequestedEventArgs e)
    {
        if (e.NameWithoutLocale.IsEquivalentTo("Data/Events/Mountain"))
        {
            e.Edit(editor =>
            {
                var data = editor.AsDictionary<string, string>().Data;

                data[CutScenes.SceneIds.Intro] = SdvEvent(@$"distantBanjo
82 22
farmer 79 14 1

addConversationTopic {CutScenes.ConvoTopicIds.Intro} {CutScenes.DaysBetweenGeorgeEvents}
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
{WarpShop.EventCommands.NorvinSay} ""Well... You still gotta pay the toll.""
pause 3000

pause 1000
emote farmer 36
pause 500
move farmer -4 0 3

{WarpShop.EventCommands.NorvinSay} ""Okay be that way. Can't cross the bridge until you pay up!""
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
                var data_events_town = editor.AsDictionary<string, string>().Data;
                data_events_town[IF($"{CutScenes.SceneIds.GeorgeVisitPlayer}/w sunny/t 900 1400/e {CutScenes.SceneIds.Intro}/f Evelyn 500 George 500/z winter")] =
                    SdvEvent($@"spring_day_ambient
45 62
farmer 40 60 1 George 51 60 2 Evelyn 50 60 1 Lewis 42 57 0 Gus 42 72 3 Jodi 40 72 1 Linus -1000 0 0 Robin -1000 0 0 Alex -1000 0 0 Sebastian -1000 0 1

addConversationTopic {CutScenes.ConvoTopicIds.GeorgeVisitPlayer} {CutScenes.DaysBetweenGeorgeEvents}
skippable
move farmer 7 0 1 true
pause 500
speak George ""I'm missing one of my favorite shows you know.$3""
speak Evelyn ""It's a rerun dear. Besides, the sun will do you good.""
speak George ""I'm in the shade.""
speak Evelyn ""Well the Doctor says you shouldn't get too much sun. The fresh air will be good for you.""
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
speak George ""Sure is a nice house Robin built. She works hard. I respect that. You should too.""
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
speak Alex ""Yeah. He got me last year.$2""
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
                data_events_town[IF($"{CutScenes.SceneIds.GeorgeVisitLeah}/w sunny/t 900 1400/e {CutScenes.SceneIds.GeorgeVisitPlayer}/!ActiveDialogueEvent {CutScenes.ConvoTopicIds.GeorgeVisitPlayer}/f Evelyn 500 George 500/z winter")] =
                    SdvEvent($@"spring_day_ambient
45 62
farmer 30 64 1 George 51 60 2 Evelyn 50 60 1 Lewis 42 57 0 Gus 42 72 3 Jodi 40 72 1 Linus -1000 0 0 Maru -1000 0 0 Alex -1000 0 0 Sebastian -1000 0 1 Leah 40 60 1

addConversationTopic {CutScenes.ConvoTopicIds.GeorgeVisitLeah} 28
skippable
move farmer 7 0 1 true
move Leah 7 0 1 true
pause 500
speak George ""I'm missing one of my favorite shows, you know.$3""
speak Evelyn ""You must have seen that episode a hundred times already, dear.""
speak George ""Maybe I wanted to see it a hundred and one times.""
speak Evelyn ""Well, the fresh air will do you good.""
speak George ""Bah. If I could actually go somewhere it'd be different; sitting here just makes me grumpy.""
pause 1000
move Evelyn -1 0 3
speak Evelyn ""Leah! So nice to see you!$1""
speak Leah ""Hi Evelyn!  George, I couldn't help but overhear - would you like me to walk with you?""

pause 500
animate George false true 400 0 20
pause 500
emote George 32 /-- smile
stopAnimation George
pause 1000

speak George ""Well, it'd be nice to go up by the community center...$1""
speak Leah ""It's a bit of a workout! But I had a bowl of kale and carrot kimchi before I left so I should be up for it!""

fade
viewport -1000 -1000
warp George 53 25 true
faceDirection George 0
warp Leah 52 25 true
faceDirection Leah 0
warp farmer 48 33
faceDirection farmer 1
viewport 53 25 true
pause 2000

faceDirection George 3
faceDirection Leah 1
speak Leah ""Sometimes I come here to pick wild berries.""
speak George ""I used pick berries up here too. But did you know that the really good stuff is up beyond Robin's house.""
speak Leah ""You think so? I rarely go up there! Robin tells me there's wild leek and hazelnuts to be found up there.""
speak George ""Not just that!  Sometimes you can get cave carrots!  Imagine that in your Kale Kimchi.$1""
speak Leah ""REALLY?! I'd love to try that! Do you think we can make it?$1""
speak George ""The kale says you can!$1""
move Leah 5 0 1 George 5 0 1
fade

viewport -1000 -1000
changeLocation Mountain
viewport -1000 -1000

warp Linus 28 9
faceDirection Linus 1

warp George 41 25
faceDirection George 0
warp Leah 41 26
faceDirection farmer 0
warp Maru 34 29
faceDirection Maru 1
warp farmer 20 30

viewport George clamp true fade true
fade false
textAboveHead Leah ""Think we'll find any?""
move Leah 0 -5 0 George 0 -5 0 Maru 5 0 1 farmer 5 0 1
textAboveHead George ""Only if we look!""
move Leah 0 -10 0 George 0 -10 0 true
faceDirection Maru 0
pause 500

emote Maru 8 /-- qmark
move Maru -10 0 3 farmer 10 0 1 true
fade
viewport -1000 -1000
waitForAllStationary

warp George 64 11
faceDirection George 1
warp Leah 63 11
faceDirection Leah 1

viewport 70 19 clamp true
fade false
pause 700
speak George ""Let's try closer to the river.""
move Leah 5 0 1 George 5 0 1
speak George ""Wait! I think there's some behind that tree!""
faceDirection George 0
emote Leah 16 /-- exclamation
speed Leah 2
move Leah 0 -1 0

speed George 6
advancedmove George false 11 0  0 13  1 0  0 1  5 0  4 1
pause 200
faceDirection Leah 1
emote Leah 16 true
pause 200
jump Leah
pause 200
viewport move 4 1 3200
speed Leah 6
move Leah 0 1 1
speed Leah 6
move Leah 7 0 2
WarpNet2_NorvinWarpIn
speed Leah 6
move Leah 5 0 2
WarpNet2_NorvinSay ""Hold it! Pay the Toll!""
speed Leah 6
move Leah 0 12 1
pause 250
animate Leah true false 2000 24
pause 500
jump Leah
pause 500
stopanimation Leah
animate Leah false false 2000 25
emote Leah 16 /-- exclamation
shake Leah 5000

speak George ""Ha! I'm back!$1""
speak Norvin ""Sigh. Pay the toll.""
faceDirection George 3
speak George ""Don't worry about this fool. He's harmless. Useless too.""
animate Leah false false 2000 25
speak Leah ""Bbbbuttt!  That's a TROLL! They EAT people!$6""
stopanimation Leah
speak Norvin ""I wouldn't eat you, my lovely. But him...""
faceDirection George 0
speak Norvin ""Lightly breaded, pan-friend, on toast with a sprinkling of parmesan...""
speak George ""You'd have to catch me first, and you can't even catch a cold.""
fade


viewport -1000 -1000
warp Alex 81 20
faceDirection Alex 2
warp Maru 78 15
faceDirection Maru 2
warp farmer 77 15
faceDirection farmer 2
warp Sebastian 69 20
animate Sebastian false true 110 16 17 18 19 20 21 21 21 21 21 21 21 21 22 23 16 16 16 16 16 16 16 16 16 16 16 16 16 16 16 16 16 16
viewport Alex clamp true
fade false
faceDirection Leah 0
emote Leah 16 /-- exclamation
move Alex 0 6 1 true
faceDirection Leah 0
jump Leah 1
pause 400
faceDirection Leah 1
waitForAllStationary

faceDirection George 3
speak George ""Alex! It's about time you got here.""
faceDirection Leah 2
speak George ""I'm done telling this loser where he can put his 'tolls'.""
speed George 2
move George -5 0 0 true
faceDirection Leah 1
WarpNet2_NorvinSay ""Hold it, pay the toll!""
emote Leah 8 /-- qmark
waitForAllStationary
faceDirection George 0
faceDirection Alex 0
faceDirection Leah 2
textAboveHead George ""Save it, Lunkhead.""
speed Alex 2
speed George 2
faceDirection Leah 2
move George 0 -3 0 Alex 0 -3 3
faceDirection Alex 3
textAboveHead Alex ""Cmon, I'll walk you home.""
pause 500
speed Alex 2
speed George 2
move George 0 -3 0 Alex 0 -3 3 true
WarpNet2_NorvinSay ""...whatever...""
WarpNet2_NorvinWarpOut
pause 500
end fade
");
            });
        }
        else if (e.NameWithoutLocale.IsEquivalentTo("Data/Events/JoshHouse"))
        {
            e.Edit(editor =>
            {
                var data_events_joshHouse = editor.AsDictionary<string, string>().Data;
                data_events_joshHouse[
                        IF(
                            $"{CutScenes.SceneIds.GeorgeVisitSam}/w sunny/t 900 1400/e {CutScenes.SceneIds.GeorgeVisitLeah}/!ActiveDialogueEvent {CutScenes.ConvoTopicIds.GeorgeVisitLeah}/z winter/Year 2")] =
                    SdvEvent($@"spring_day_ambient
45 62
farmer 5 17 3 George 16 22 0 Evelyn 3 17 1 Sam 14 22 1 Maru -1000 0 0 Alex -1000 0 0 Sebastian -1000 0 1

addConversationTopic {CutScenes.ConvoTopicIds.GeorgeVisitSam} 28
skippable
pause 2000
move farmer 0 2 1
speak Sam ""Hi Mr. Mullner. Mayor Lewis says I can work off my community service hours by helping you get out of the house more.""
move farmer 4 0 2
speak George ""Bah. Nonsense.""
move farmer 0 2 2 true
emote George 32 /-- smile
faceDirection George 3
speak George ""Well... it might be nice to go up by the community center.""
waitForAllStationary
faceDirection farmer 1
speak Sam ""...at which point you'll try to trick me into taking you up to the mountain.$5""
emote George 12 true /-- grumble
pause 1000
speak Sam ""Don't worry, I get it, and I'm all in. But if anybody asks...""
speak George ""...there were tales of pirate treasure.$1""
speak Sam ""Yarr...$1""
move farmer 0 2 2 true
pause 250
fade
waitForAllStationary

viewport -1000 -1000
changeLocation Mountain
viewport -1000 -1000
warp George 86 25
faceDirection George 0
warp Evelyn 81 25
faceDirection Evelyn 1
warp Alex 82 26
faceDirection Alex 1
warp Sam 76 15
faceDirection Sam 3
warp Sebastian 75 15
faceDirection Sebastian 1
warp farmer 78 21
faceDirection farmer 0
WarpNet2_NorvinFaceDirection 2 /-- Puts Norvin in his booth, facing George

viewport 76 15

pause 500
speak Sebastian ""Mayor Lewis isn't gonna be pleased.$1""
speak Sam ""George is on-side.""
speak Sebastian ""Mmm.. Check and mate.""
pause 1000
speak Sebastian ""Still, there'll be repercussions.""
speak Sam ""Worth it.""
pause 500
viewport move 7 5 1500
pause 500

faceDirection farmer 1
pause 1000
speak Evelyn ""George! You apologize to that nice troll!""
emote George 12 true /-- grumble
pause 500
speak Norvin ""I don't want an apology, just the toll.""
textAboveHead Evelyn ""Alright.""
move Evelyn 4 0 0
speak Evelyn ""Mr. Troll, how much is the toll to cross the bridge?""
speak Norvin ""100g.""
emote Evelyn 16 /-- Exclam
speak Evelyn ""100! Surely that's for all of us.""
speak Norvin ""Per person.""
speak Evelyn ""What about the senior discount?""
speak Norvin ""85g each over 60.""
speak Evelyn ""That's highway robbery!""
speak Norvin ""Sorry, that's the set rate.""
emote Evelyn 12 true /-- grumble
pause 2000
speak Evelyn ""!! Does your mother know what you do here?!""
pause 1000
faceDirection Evelyn 1
faceDirection George 3
speak Evelyn ""George, let's go home.""
pause 500
speed Evelyn 1
speed George 1
textAboveHead Evelyn ""100g! The nerve!""
move Evelyn -4 0 0 George -4 0 0
speed Evelyn 1
speed George 1
speed Alex 1
WarpNet2_NorvinFaceDirection 3
move Evelyn  0 -1 0 George 0 -1 0 Alex 0 -1 0
speak Norvin ""...at least I won't miss the end of Magnum P.I.""
faceDirection George 1
speak George ""Magnum PI? What channel?""
speak Norvin ""IRC - Infinite Rerun Channel.""
speak George ""Bah. Magnum PI is a dumb show.""
speak Norvin ""Suit yourself.""
pause 500
WarpNet2_NorvinWarpOut
pause 500
faceDirection George 0
pause 1500
speed Evelyn 1
speed George 1
speed Alex 1
move Evelyn  0 -5 0 George 0 -5 0 Alex 0 -5 0 true
pause 1000
textAboveHead George ""Alex, can we hurry it up a little?""
pause 500
globalFade 0.0055 /-- 3 second fadeout
viewport -1000 -1000
end
");
            });
        }
        else if (e.NameWithoutLocale.IsEquivalentTo("Data/Events/Saloon"))
        {
            e.Edit(editor =>
            {
                var data_events_town = editor.AsDictionary<string, string>().Data;
                data_events_town[
                        IF(
                            $"{CutScenes.SceneIds.LewisClaimsCredit}/t 1600 2400/e {CutScenes.SceneIds.GeorgeVisitSam}")] =
                    SdvEvent($@"Saloon1
17 20
farmer 16 20 0 Lewis 17 20 0 Gus 17 18 2 Kent 14 21 3 Emily 10 18 2 Harvey 10 20 0 Shane 21 17 2 Clint 16 23 1 Willy 18 22 2 Pam 7 18 1

skippable
move Kent 4 0 2
move Kent 0 -1 3
pause 1000
facedirection Lewis 1 true
facedirection farmer 1
speak Kent ""Lewis, I just wanted to apologize for my Son's behavior. Taking George up to bait that troll was not in the spirit of community service.$2""
speak Lewis ""There's no need, Kent.""
speak Kent ""...but that story about George tricking him. Clearly he...""
speak Lewis ""Lied or not, it doesn't matter. He did exactly what I intended him to do.""
speak Kent ""...but...""
speak Lewis ""That troll is harmless, there was never any danger and George got out of the house for the whole afternoon and got plenty of exercise.""
speak Kent ""...but Sam thinks he...""
speak Lewis ""Wheels... Wheels within wheels.""
speak Gus ""Hah, there he goes again. Pretending like he's got a plan.$1""
faceDirection Lewis 0
speak Lewis ""Once might be a coincidence...$3""
speak Gus ""WAIT!""
speak Gus ""Leah!?! You maneuvered her into...$2""
speak Lewis ""*I* didn't maneuver. George maneuvered. I just nudged.""
speak Gus ""The poor woman was scared out of her wits!""
pause 1000
speak Lewis ""She was never in any real danger.""
speak Lewis ""Some people pay good money for that kind of excitement.$1""
pause 1000
speak Lewis ""I wonder if she ever got any Cave Carrot Kimchi...""
addQuest {QuestIds.CaveCarrotForLeah}
end");
            });
        }
        else if (e.NameWithoutLocale.IsEquivalentTo("Data/Quests"))
        {
            e.Edit(asset =>
            {
                var data = asset.AsDictionary<string, string>().Data;

                data[QuestIds.CaveCarrotForLeah] = SdvQuest(
                    "ItemDelivery" + "/" +
                    "Cave Carrot Kimchi." + "/" +
                    "Bring Leah a Cave Carrot for that long-anticipated Cave Carrot Kimchi." + "/" +
                    "Bring Leah a Cave Carrot/" + // objective instructions (not needed)
                    "Leah (O)78" + "/" + // Cave Carrot
                    "-1" + "/" + // no follow-on-quest
                    "0" + "/" +   // no cash
                    "-1/" +   // no reward description
                    "true" + "/" + // cancellable
                    "Ha ha! Thanks!$h#$b#I'm over my scare, and I really do want to try cave carrot kimchi.#$b#Oh yes, I figured out that Lewis pointed me at George's bear trap.#$b#I have to admit that my world did get a little bigger that day.#$b#I'm still working on an appropriate 'thank-you gift' for the both of them!$h");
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
        else if (e.NameWithoutLocale.IsEquivalentTo("Portraits/Norvin"))
        {
            e.LoadFromModFile<Texture2D>("assets/norvin-portrait.png", AssetLoadPriority.Medium);
        }
        else if (e.NameWithoutLocale.IsEquivalentTo("Characters/Dialogue/Evelyn"))
        {
            e.Edit(editor =>
            {
                var data = editor.AsDictionary<string, string>().Data;
                data[ConvoTopicIds.EvelynThreatensCookies] = L("Why does George say such awful things to that troll? It breaks my heart...$s#$b#Oh I know! A warm cookie softens the hardest heart. I'll bake him a nice big batch!$h");
                data[ConvoTopicIds.CookieTinReturned] = L("I knew that troll was the good sort. He wrote such a lovely thank-you note!$h");
            });
        }
        else if (e.NameWithoutLocale.IsEquivalentTo("Characters/Dialogue/Robin"))
        {
            e.Edit(editor =>
            {
                var data = editor.AsDictionary<string, string>().Data;
                data[ConvoTopicIds.RobinGetsCookies] = L("@ - you're not gonna believe this. There I was chatting with the girls at the shop when Evelyn comes up to me with a tin full of cookies.#$b#I wondered what I'd done to deserve the honor when she up and says that she wants me to deliver them to the troll by the bridge!$5#$b#What could I do??  I had to agree to deliver them.#$b#$q -1 null#What should I do?!!#$r -1 0 WarpNetworkReimagined_c1#Bury them in the back yard and tell Evelyn you delivered them.#$r -1 0 WarpNetworkReimagined_c1#Let me carry them out there.#$r -1 0 WarpNetworkReimagined_c1#Just bring 'em out there. The troll's not so bad.");
                data["WarpNetworkReimagined_c1"] = L("Sigh. It's tempting, but I told Evelyn I would, so I'll just have to suck it up and do it. George clearly isn't afraid, why should I be?#$b#Still. I'm gonna bring my axe.$3");
            });
        }
        else if (e.NameWithoutLocale.IsEquivalentTo("Characters/Dialogue/Sebastian"))
        {
            e.Edit(editor =>
            {
                var data = editor.AsDictionary<string, string>().Data;
                data[ConvoTopicIds.GeorgeVisitPlayer] = L("George going at it with that troll... I think there's a life lesson in there for me somewhere.");
                data[ConvoTopicIds.GeorgeVisitLeah] = L("Weird hobby, arguing with trolls. I guess weird hobbies are what you do in small towns.");
                data[ConvoTopicIds.GeorgeVisitSam] = L("I've seen Maru out talking to that troll more than a few times.#$b#...#$b#I'm just sayin'...$5");
                data[ConvoTopicIds.CookieTinReturned] = L("So the troll likes Granny Evelyn's cookies.#$b#I guess he's got the dentition for it.$1");
            });
        }
        else if (e.NameWithoutLocale.IsEquivalentTo("Characters/Dialogue/Alex"))
        {
            e.Edit(editor =>
            {
                var data = editor.AsDictionary<string, string>().Data;
                data[ConvoTopicIds.CookieTinReturned] = L("That troll ate a whole batch of Gran's cookies.#$b#He's tougher than he looks.");
                data[ConvoTopicIds.GeorgeVisitPlayer] = L("You gotta admit it. Pushing Gramps up that hill *is* a good quad workout.");
            });
        }
        else if (e.NameWithoutLocale.IsEquivalentTo("Characters/Dialogue/Demetrius"))
        {
            e.Edit(editor =>
            {
                var data = editor.AsDictionary<string, string>().Data;
                data[ConvoTopicIds.GeorgeVisitPlayer] = L("I've started wondering whether bridge trolls are territorial or social.");
                data[ConvoTopicIds.GeorgeVisitLeah] = L("I'd like to study the troll more closely, but my grant terms forbid it.#$b#I think it's the insurance company talking.");
            });
        }
        else if (e.NameWithoutLocale.IsEquivalentTo("Characters/Dialogue/Elliot"))
        {
            e.Edit(editor =>
            {
                var data = editor.AsDictionary<string, string>().Data;
                data[ConvoTopicIds.GeorgeVisitLeah] = L("George and Norvin... what a compelling pair of adversaries! One a stubborn knight tilting at shadows from his chair, the other a brooding guardian of the crossing...#$b#But soft—the REAL tragedy falls on the poor soul inveigled into the role of Rocinante.$h");
                data[ConvoTopicIds.CookieTinReturned] = L("Evelyn's gift for George's mountain nemesis is truly touching.#$b#A peace! Forged through baked goods! May the truce prove as durable as the cookies.$h");
            });
        }
        else if (e.NameWithoutLocale.IsEquivalentTo("Characters/Dialogue/Maru"))
        {
            e.Edit(editor =>
            {
                var data = editor.AsDictionary<string, string>().Data;
                data[ConvoTopicIds.GeorgeVisitLeah] = L("Norvin—that's the troll that's out by the old bridge—he's such a tender soul.$2#$b#"
                                                          +"He really wants to be on the landscaping committee of his condo's HOA board, "
                                                          +"but they keep re-electing him to the fines-collection position; they say he has a knack for it.");
            });
        }
        else if (e.NameWithoutLocale.IsEquivalentTo("Characters/Dialogue/Leah"))
        {
            e.Edit(editor =>
            {
                var data = editor.AsDictionary<string, string>().Data;
                data[ConvoTopicIds.GeorgeVisitLeah] = L("I was pretty shaken up by that troll. I was glad to accept Alex's offer to walk me home.#$b#You know, he can be a real gentleman when he wants to be.");
            });
        }
        else if (e.NameWithoutLocale.IsEquivalentTo("Data/Mail"))
        {
            e.Edit(editor =>
            {
                var data = editor.AsDictionary<string, string>().Data;
                data[MailIds.NorvinReturnsTin] = L(@"@,^I just had to tell you about this! You remember I had those cookies to deliver to the troll? Well I screwed myself up and went over there, axe at the ready. The troll was very gracious and thanked me profusely and well, that was the end of that!^^UNTIL THIS MORNING when there was a knock on the door and THERE THE TROLL WAS, all 9'13"" of him! He thanked me for bringing the cookies, said a kind word for Evelyn, bent down and handed me the cookie tin with a hand-written thank-you note attached!^  - Robin[#]The Troll returned the tin!");
            });
        }
    }
}
