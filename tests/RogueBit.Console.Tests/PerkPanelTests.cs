using RogueBit.Console;
using RogueBit.Core.Entities;
using Xunit;

namespace RogueBit.Console.Tests;

/// <summary>What the player reads about perks, and that it fits in the window.</summary>
public class PerkPanelTests
{
    [Fact]
    public void EachPerkOnOfferHasItsLetterItsNameAndWhatItDoes()
    {
        string[] lines = PerkPanel.Lines([Perk.Tough, Perk.LightStep, Perk.Lunge], depth: 4);

        Assert.Equal("Floor 4. Choose a perk.", lines[0]);
        Assert.Contains("a) Tough", lines);
        Assert.Contains("b) Light step", lines);
        Assert.Contains("c) Lunge", lines);
        Assert.Contains($"   {Perk.LightStep.Describe()}", lines);
    }

    [Fact]
    public void NoPerksSayNothing()
    {
        Assert.Equal(string.Empty, PerkPanel.Summary([]));
    }

    [Fact]
    public void APerkTakenTwiceIsCounted()
    {
        Assert.Equal("Tough x2/Lunge", PerkPanel.Summary([Perk.Tough, Perk.Lunge, Perk.Tough]));
    }

    [Fact]
    public void TheLongestSetOfNinePerksFitsInTheWindow()
    {
        Perk[] rules = [.. PerkRules.All.Where(p => !p.CanRepeat())];
        Perk[] numbers = [.. PerkRules.All.Where(p => p.CanRepeat())];

        foreach (Perk left in numbers)
        {
            Perk[] nine = [.. rules, .. numbers.Where(p => p != left)];

            // Three cells on each side, which is what the last panel leaves.
            Assert.Equal(9, nine.Length);
            Assert.InRange(PerkPanel.Summary(nine).Length, 1, GameScreen.ScreenWidth - 6);
        }
    }
}
