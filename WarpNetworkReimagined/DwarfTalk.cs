namespace WarpNetworkReimagined;

public class DwarfTalk : ModLet
{
    private static class ConvoTopicIds
    {
        public const string IntroMessageId = "WarpNetworkReimagined.DwarfIntro";
        public static string BlurbId(int n) => $"WarpNetworkReimagined.DwarfBlurb{n}";
    }

    private const string DwarfTalkModDataId = "WarpNetworkReimagined.DwarfTalkTimer";

    public override void Entry(ModEntry mod)
    {
        base.Entry(mod);
        mod.Helper.Events.GameLoop.DayStarted += this.GameLoopOnDayStarted;
        mod.Helper.Events.Content.AssetRequested += this.ContentOnAssetRequested;
    }

    private void ContentOnAssetRequested(object? sender, AssetRequestedEventArgs e)
    {
        if (e.NameWithoutLocale.IsEquivalentTo("Characters/Dialogue/Dwarf"))
        {
            e.Edit(editor =>
            {
                var data = editor.AsDictionary<string, string>().Data;
                data[ConvoTopicIds.IntroMessageId] = DwarfTalk.IntroMessage;
                for (int i = 0; i < DwarfTalk.Blurb.Length; ++i)
                {
                    data[ConvoTopicIds.BlurbId(i)] = DwarfTalk.Blurb[i];
                }
            });
        }
    }

    private bool hasMarionberry()
    {
        return Game1.player.Items.Any(i => i?.QualifiedItemId == Marionberry.MarionberryQiid);
    }

    private const int DaysBetweenTopics = 8;

    private void GameLoopOnDayStarted(object? sender, DayStartedEventArgs e)
    {
        if (Game1.player.activeDialogueEvents.ContainsKey(ConvoTopicIds.IntroMessageId))
        {
            var data = this.Read();
            string messageToRead = data.AlreadySeen.Count == 0 ? ConvoTopicIds.IntroMessageId : ConvoTopicIds.BlurbId(data.AlreadySeen[0]);

            if (!CutScenes.NpcHasSpewedConversationTopic("Dwarf", messageToRead))
            {
                // Nothing to do - we're waiting for the player to visit the dwarf
            }
            else if (data.TimeToSwitch > 1)
            {
                this.Write(data with { TimeToSwitch = data.TimeToSwitch - 1 });
            }
            else if (data.AlreadySeen.Count < DwarfTalk.Blurb.Length)
            {
                List<int> possibles = Enumerable.Range(0, DwarfTalk.Blurb.Length).Except(data.AlreadySeen).ToList();
                int chosenTopicId = possibles[Game1.random.Next(possibles.Count)];
                Game1.player.activeDialogueEvents[ConvoTopicIds.BlurbId(chosenTopicId)] = 9999;
                this.Write(new FarmerModData(DwarfTalk.DaysBetweenTopics, [ chosenTopicId, .. data.AlreadySeen ]));
            }
        }
        else if (Game1.player.canUnderstandDwarves && this.hasMarionberry() && Game1.player.getFriendshipLevelForNPC("Dwarf") > 50)
        {
            Game1.player.activeDialogueEvents.Add(ConvoTopicIds.IntroMessageId, 99999);
        }
    }

    private record FarmerModData(int TimeToSwitch, List<int> AlreadySeen);

    private FarmerModData Read()
    {
        if (Game1.player.modData.TryGetValue(DwarfTalk.DwarfTalkModDataId, out string? raw))
        {
            try
            {
                var l = raw.Split(' ').Select(int.Parse).ToList();
                int time = l[0];
                l.RemoveAt(0);
                return new FarmerModData(time, l);
            }
            catch
            {
                this.LogError($"Player's DwarfTalk ModData is malformed: '{raw}'");
            }
        }
        return new FarmerModData(DaysBetweenTopics, []);
    }

    private void Write(FarmerModData data)
    {
        Game1.player.modData[DwarfTalk.DwarfTalkModDataId] = string.Join(" ", [data.TimeToSwitch, .. data.AlreadySeen]);
    }

    private static readonly string IntroMessage = L("I see you have one of those Marionberries.  That's old dwarf tech.  We moved on from that years ago.#$b#The new hotness is 'dual-presence' - you're just talking to a projection of me now.  The real me is stuck in a meeting right now.#$b#Many of us are unsure if it was actually a step forward.");

    private static readonly string[] Blurb =
    [
        L("You'd think being in two places at once would free up your schedule.#$b#Turns out they just schedule twice as many meetings."),
        L("The real me just got out of the annual beard compliance review.  Mine turned out okay, but Strombar's got flagged for asymmetry and now it's a whole thing."),
        L("You know those Marionberries weren't designed for personal transport...#$b#I'm sure you'll be fine.#$b#Probably."),
        L("My upcoming meeting is titled \"Stalactites, cultural treasure or safety hazard?\".#$b#Some dwarves just can't dodge, I guess."),
        L("Buy something, please! The real me is enduring hour four of a debate over the definition of 'underground'.#$b#Apparently the people who live under the people who live underground are offended."),
        L("You can't say dwarves never agree on anything: We finally reached agreement that an abandoned mine shaft can be zoned as open space and turned into a park!#$b#But now there's an argument over which way the benches should face."),
        L("You wouldn't happen to know anything about parliamentary procedure, would you?#$b#Strombar's trying to table a motion, but the chairman says we haven't established what constitutes a table."),
        L("There's a proposal to designate a section of tunnel as a scenic corridor.#$b#But the Office of Subterranean Heritage says installing lights would constitute an unauthorized alteration of the natural darkness."),
        L("It won't surprise you to hear that the Morale Committee has proposed replacing my team's annual bonus with a recognition program.#$b#Strombar asked whether recognition could be exchanged for groceries, and now he's under review."),
        L("The real me has to attend another mandatory workplace satisfaction seminar.#$b#If I seem distracted, it's because I'm filling out a survey about whether I feel sufficiently engaged.")
    ];
}
