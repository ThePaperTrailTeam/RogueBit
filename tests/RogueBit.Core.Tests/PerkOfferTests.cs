using RogueBit.Core;
using RogueBit.Core.Entities;
using Xunit;

namespace RogueBit.Core.Tests;

/// <summary>When a floor offers perks, which ones, and what that leaves alone.</summary>
public class PerkOfferTests
{
    private static void GoDown(Run run)
    {
        run.Player.Position = run.Map.StairsDown;
        Assert.Equal(ActionResult.Took, run.Descend());
    }

    [Fact]
    public void TheFirstFloorOffersNothing()
    {
        Assert.Empty(new Run(seed: 3).PerkOffer);
    }

    [Fact]
    public void ANewFloorOffersThreeDifferentPerks()
    {
        Run run = new(seed: 3);

        GoDown(run);

        Assert.Equal(3, run.PerkOffer.Count);
        Assert.Equal(3, run.PerkOffer.Distinct().Count());
    }

    [Fact]
    public void AFullRunGivesNinePicks()
    {
        Run run = new(seed: 3);

        while (run.Depth < GameRules.FinalDepth)
        {
            GoDown(run);
            Assert.Equal(ActionResult.Took, run.ChoosePerk(run.PerkOffer[0]));
        }

        Assert.Equal(9, run.Player.Perks.Count);
    }

    [Fact]
    public void AFloorSeenBeforeOffersNothing()
    {
        Run run = new(seed: 3);
        GoDown(run);
        run.ChoosePerk(run.PerkOffer[0]);

        Assert.Equal(ActionResult.Took, run.Ascend());
        Assert.Empty(run.PerkOffer);

        GoDown(run);
        Assert.Empty(run.PerkOffer);
    }

    [Fact]
    public void NothingElseHappensUntilAPerkIsChosen()
    {
        Run run = new(seed: 3);
        GoDown(run);
        int turns = run.Turns;

        Assert.All(Directions.All, step => Assert.Equal(ActionResult.Refused, run.Move(step)));
        Assert.Equal(ActionResult.Refused, run.Wait());
        Assert.Equal(ActionResult.Refused, run.PickUp());
        Assert.Equal(ActionResult.Refused, run.TakeStairs());
        Assert.Equal(turns, run.Turns);

        run.ChoosePerk(run.PerkOffer[0]);

        Assert.Equal(ActionResult.Took, run.Wait());
    }

    [Fact]
    public void ChoosingTakesThePerkAndCostsNoTurn()
    {
        Run run = new(seed: 3);
        GoDown(run);
        Perk wanted = run.PerkOffer[1];
        int turns = run.Turns;

        Assert.Equal(ActionResult.Took, run.ChoosePerk(wanted));

        Assert.Equal([wanted], run.Player.Perks);
        Assert.Empty(run.PerkOffer);
        Assert.Equal(turns, run.Turns);
        Assert.Contains(run.Log.Messages, m => m.Text.Contains(wanted.Name(), StringComparison.Ordinal));
    }

    [Fact]
    public void APerkThatIsNotOnOfferIsRefused()
    {
        Run run = new(seed: 3);
        Assert.Equal(ActionResult.Refused, run.ChoosePerk(Perk.Tough));

        GoDown(run);
        Perk missing = PerkRules.All.First(p => !run.PerkOffer.Contains(p));

        Assert.Equal(ActionResult.Refused, run.ChoosePerk(missing));
        Assert.Empty(run.Player.Perks);
        Assert.Equal(3, run.PerkOffer.Count);
    }

    [Fact]
    public void ARulePerkIsNotOfferedAgain()
    {
        Perk[] held = [Perk.Trapwise, Perk.LightStep, Perk.Muffled, Perk.Lunge, Perk.Scrounger, Perk.Bloodlust];

        for (int seed = 0; seed < 50; seed++)
        {
            Assert.DoesNotContain(PerkRules.Offer(seed, depth: 4, held), held.Contains);
        }
    }

    [Fact]
    public void TheSameSeedAndTheSamePicksGiveTheSameOffers()
    {
        static List<Perk> Offers(int seed)
        {
            Run run = new(seed);
            List<Perk> seen = [];

            while (run.Depth < GameRules.FinalDepth)
            {
                GoDown(run);
                seen.AddRange(run.PerkOffer);
                run.ChoosePerk(run.PerkOffer[2]);
            }

            return seen;
        }

        Assert.Equal(Offers(77), Offers(77));
        Assert.NotEqual(Offers(77), Offers(78));
    }

    [Fact]
    public void EveryPerkIsOfferedAboutAsOftenAsAnyOther()
    {
        Dictionary<Perk, int> count = PerkRules.All.ToDictionary(p => p, _ => 0);

        for (int seed = 0; seed < 1000; seed++)
        {
            foreach (Perk perk in PerkRules.Offer(seed, depth: 2, [])) count[perk]++;
        }

        // Three thousand places shared by ten perks is three hundred each.
        Assert.All(count.Values, n => Assert.InRange(n, 200, 400));
    }

    [Fact]
    public void WhichPerkIsTakenDoesNotChangeTheFloorsBelow()
    {
        static string[] Bottom(int pick)
        {
            Run run = new(seed: 5);
            List<string> floors = [];

            while (run.Depth < GameRules.FinalDepth)
            {
                GoDown(run);
                run.ChoosePerk(run.PerkOffer[pick]);
                floors.AddRange(MapBuilder.Render(run.Map));
                floors.AddRange(run.Monsters.Select(m => $"{m.Name} {m.Position}"));
                floors.AddRange(run.Items.Select(i => $"{i.Name} {i.Position}"));
            }

            return [.. floors];
        }

        Assert.Equal(Bottom(0), Bottom(1));
        Assert.Equal(Bottom(0), Bottom(2));
    }
}
