namespace RogueBit.Core.Entities;

/// <summary>Something the player picks on a new floor and keeps until the run ends.</summary>
public enum Perk
{
    /// <summary>Raises the most health the player can have.</summary>
    Tough,

    /// <summary>Raises power.</summary>
    Strong,

    /// <summary>Raises defence.</summary>
    Guarded,

    /// <summary>Makes each potion heal more.</summary>
    Medic,

    /// <summary>Shows armed traps that are in view.</summary>
    Trapwise,

    /// <summary>Stops traps from going off under the player.</summary>
    LightStep,

    /// <summary>Shortens how far the call of a howler carries.</summary>
    Muffled,

    /// <summary>Makes a diagonal attack hit harder.</summary>
    Lunge,

    /// <summary>Doubles what a coin on the floor is worth.</summary>
    Scrounger,

    /// <summary>Heals the player for each kill.</summary>
    Bloodlust,
}

/// <summary>
/// What each perk is worth, and the words for it.
///
/// The numbers are here and not in the run, so the balance of the perks can be
/// read in one place. <see cref="SpawnTable"/> does the same for the floors.
/// </summary>
public static class PerkRules
{
    public const int ToughHealth = 5;
    public const int StrongPower = 1;
    public const int GuardedDefence = 1;
    public const int MedicHealing = 4;
    public const int MuffledCallRadius = 6;
    public const int LungeDamage = 2;
    public const int ScroungerFactor = 2;
    public const int BloodlustHealing = 2;

    /// <summary>Every perk there is, in a fixed order.</summary>
    public static IReadOnlyList<Perk> All { get; } = Enum.GetValues<Perk>();

    /// <summary>
    /// True when a perk is only a number, so a second one adds to the first.
    /// A perk that changes a rule does nothing the second time.
    /// </summary>
    public static bool CanRepeat(this Perk perk) =>
        perk is Perk.Tough or Perk.Strong or Perk.Guarded or Perk.Medic;

    /// <summary>The name the player reads.</summary>
    public static string Name(this Perk perk) => perk switch
    {
        Perk.LightStep => "Light step",
        _ => perk.ToString(),
    };

    /// <summary>One line that tells what a perk does.</summary>
    public static string Describe(this Perk perk) => perk switch
    {
        Perk.Tough => $"Your health and its limit rise by {ToughHealth}.",
        Perk.Strong => $"Each blow you land does {StrongPower} more.",
        Perk.Guarded => $"Each blow you take does {GuardedDefence} less.",
        Perk.Medic => $"Each potion heals {MedicHealing} more.",
        Perk.Trapwise => "You see hidden traps in view.",
        Perk.LightStep => "Traps do not go off under you.",
        Perk.Muffled => $"A howler's call carries {MuffledCallRadius} cells, not {SpawnTable.CallRadius}.",
        Perk.Lunge => $"A diagonal attack does {LungeDamage} more.",
        Perk.Scrounger => "Coins on the floor are worth double.",
        Perk.Bloodlust => $"Each kill by your hand heals {BloodlustHealing}.",
        _ => throw new ArgumentOutOfRangeException(nameof(perk), perk, "That is not a perk."),
    };

    /// <summary>How many perks a new floor offers.</summary>
    public const int OfferSize = 3;

    /// <summary>The first stream of chance that offers use. Each floor has its own.</summary>
    private const int FirstOfferStream = 1000;

    /// <summary>
    /// The perks a floor offers to a player who holds these ones.
    ///
    /// The offer has a source of chance of its own. If it used the dice of the
    /// run, a pick would change every floor below it.
    /// </summary>
    internal static IReadOnlyList<Perk> Offer(int seed, int depth, IReadOnlyCollection<Perk> held)
    {
        SeededRandom random = SeededRandom.OnStream(seed, FirstOfferStream + depth);
        List<Perk> open = [.. All.Where(p => p.CanRepeat() || !held.Contains(p))];

        random.Shuffle(open);
        return open[..OfferSize];
    }
}
