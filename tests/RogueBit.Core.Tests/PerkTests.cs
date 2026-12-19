using RogueBit.Core;
using RogueBit.Core.Entities;
using Xunit;

namespace RogueBit.Core.Tests;

/// <summary>What a perk does to the player who takes it.</summary>
public class PerkTests
{
    private static Player Somebody() => new(new Position(1, 1));

    [Fact]
    public void ToughRaisesHealthAndTheMostOfIt()
    {
        Player player = Somebody();
        int most = player.MaxHealth;
        player.TakeDamage(10);
        int health = player.Health;

        player.TakePerk(Perk.Tough);

        Assert.Equal(most + 5, player.MaxHealth);
        Assert.Equal(health + 5, player.Health);
    }

    [Fact]
    public void StrongAddsToPower()
    {
        Player player = Somebody();
        int before = player.Power;

        player.TakePerk(Perk.Strong);

        Assert.Equal(before + 1, player.Power);
    }

    [Fact]
    public void GuardedAddsToDefence()
    {
        Player player = Somebody();
        int before = player.Defence;

        player.TakePerk(Perk.Guarded);

        Assert.Equal(before + 1, player.Defence);
    }

    [Fact]
    public void ANumberPerkAddsUp()
    {
        Player player = Somebody();
        int before = player.Power;

        player.TakePerk(Perk.Strong);
        player.TakePerk(Perk.Strong);

        Assert.Equal(before + 2, player.Power);
        Assert.Equal([Perk.Strong, Perk.Strong], player.Perks);
    }

    [Fact]
    public void ARulePerkIsRefusedTheSecondTime()
    {
        Player player = Somebody();
        player.TakePerk(Perk.Lunge);

        Assert.Throws<InvalidOperationException>(() => player.TakePerk(Perk.Lunge));
    }

    [Fact]
    public void EveryPerkHasItsOwnNameAndItsOwnWords()
    {
        Assert.Equal(10, PerkRules.All.Count);
        Assert.Equal(PerkRules.All.Count, PerkRules.All.Select(p => p.Name()).Distinct().Count());
        Assert.Equal(PerkRules.All.Count, PerkRules.All.Select(p => p.Describe()).Distinct().Count());
    }
}
