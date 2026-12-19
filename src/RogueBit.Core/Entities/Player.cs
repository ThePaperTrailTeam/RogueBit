namespace RogueBit.Core.Entities;

using System.Diagnostics.CodeAnalysis;
using RogueBit.Core.Items;

/// <summary>The character the player moves.</summary>
public sealed class Player : Actor
{
    private readonly List<Perk> perks = [];

    public int Coins { get; private set; }

    /// <summary>Every perk taken in this run, the oldest first.</summary>
    public IReadOnlyList<Perk> Perks => perks;

    /// <summary>What the player is carrying and wearing.</summary>
    public Inventory Inventory { get; } = new();

    /// <summary>Power, with the wielded weapon counted.</summary>
    public override int Power => BasePower + Inventory.TotalPower;

    /// <summary>Defence, with the worn armour counted.</summary>
    public override int Defence => BaseDefence + Inventory.TotalDefence;

    [SetsRequiredMembers]
    public Player(Position position)
        : base(position, maxHealth: 20, power: 4, defence: 1)
    {
        Glyph = '@';
        Name = "you";
    }

    public void TakeCoins(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        Coins += amount;
    }

    /// <summary>True when the player took this perk at least once.</summary>
    public bool Has(Perk perk) => perks.Contains(perk);

    /// <summary>
    /// Takes a perk, and applies it if it is one that changes a number the
    /// player has. The others are asked about where their rule lives.
    /// </summary>
    internal void TakePerk(Perk perk)
    {
        if (!perk.CanRepeat() && Has(perk))
        {
            throw new InvalidOperationException($"The player already has {perk.Name()}.");
        }

        perks.Add(perk);

        switch (perk)
        {
            case Perk.Tough:
                RaiseMaxHealth(PerkRules.ToughHealth);
                break;

            case Perk.Strong:
                BasePower += PerkRules.StrongPower;
                break;

            case Perk.Guarded:
                BaseDefence += PerkRules.GuardedDefence;
                break;
        }
    }
}
