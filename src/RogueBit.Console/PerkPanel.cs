namespace RogueBit.Console;

using RogueBit.Core.Entities;

/// <summary>
/// The words for the perks a floor offers and for the perks a player holds.
///
/// They are here and not inside the drawing, so a test can read them without a
/// window. <see cref="EndOfRun"/> does the same for the last panel.
/// </summary>
public static class PerkPanel
{
    /// <summary>The panel that asks for a pick, the headline first.</summary>
    public static string[] Lines(IReadOnlyList<Perk> offer, int depth)
    {
        ArgumentNullException.ThrowIfNull(offer);

        List<string> lines = [$"Floor {depth}. Choose a perk.", string.Empty];

        for (int i = 0; i < offer.Count; i++)
        {
            lines.Add($"{(char)('a' + i)}) {offer[i].Name()}");
            lines.Add($"   {offer[i].Describe()}");
            lines.Add(string.Empty);
        }

        lines.Add("letter to choose, it lasts for the run");
        return [.. lines];
    }

    /// <summary>
    /// Every perk held, on one row, with a count for one taken more than once.
    /// Empty when there are none.
    /// </summary>
    public static string Summary(IReadOnlyList<Perk> held)
    {
        ArgumentNullException.ThrowIfNull(held);

        // The bar is narrow on purpose. Nine different perks have to fit on
        // one row of the window.
        return string.Join(
            '/',
            held.GroupBy(p => p).Select(g => g.Count() == 1 ? g.Key.Name() : $"{g.Key.Name()} x{g.Count()}"));
    }
}
