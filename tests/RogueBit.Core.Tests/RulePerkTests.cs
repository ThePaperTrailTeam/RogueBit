using RogueBit.Core;
using RogueBit.Core.Entities;
using RogueBit.Core.Items;
using RogueBit.Core.Map;
using Xunit;

namespace RogueBit.Core.Tests;

/// <summary>
/// The perks that change a rule. Each test builds the room it needs, and most
/// of them play the same turn with the perk and without it.
/// </summary>
public class RulePerkTests
{
    private static Run Arena(Perk? perk, Monster[]? monsters = null, Item[]? items = null)
    {
        DungeonMap map = MapBuilder.From(
            "####################",
            "#.~................#",
            "#..................#",
            "####################");
        map.Entrance = new Position(1, 1);
        map.StairsDown = new Position(18, 2);

        Floor floor = new() { Depth = 1, Map = map };
        floor.Monsters.AddRange(monsters ?? []);
        floor.Items.AddRange(items ?? []);

        Player player = new(new Position(1, 1));
        if (perk is { } taken) player.TakePerk(taken);

        return Run.Resume(new SeededRandom(1), player, [floor], depth: 1, deepestDepth: 1, turns: 0, log: []);
    }

    /// <summary>A monster that stands still and cannot hurt anybody.</summary>
    private static Monster Target(Position at, int health = 100) =>
        new(at, health, power: 0, defence: 0)
        {
            Glyph = 'g',
            Name = "a goblin",
            Behaviour = MonsterBehaviour.Chaser,
            AggroRadius = 20,
            CoinReward = 0,
        };

    [Fact]
    public void MedicMakesEachPotionHealMoreAndAddsUp()
    {
        Run run = Arena(Perk.Medic);
        run.Player.TakePerk(Perk.Medic);
        run.Player.TakeDamage(19);
        Item potion = Item.Potion(new Position(1, 1), healing: 3);
        run.Inventory.TryAdd(potion);

        run.Use(potion);

        Assert.Equal(1 + 3 + 4 + 4, run.Player.Health);
    }

    [Fact]
    public void LightStepLeavesTheTrapArmedUnderThePlayer()
    {
        Run run = Arena(Perk.LightStep);
        int before = run.Player.Health;

        run.Move(Directions.East);

        Assert.Equal(before, run.Player.Health);
        Assert.Equal(TileKind.TrapArmed, run.Map[new Position(2, 1)]);
    }

    [Fact]
    public void LightStepDoesNotHelpAMonster()
    {
        Monster goblin = Target(new Position(1, 1));
        Run run = Arena(Perk.LightStep, [goblin]);
        run.Player.Position = new Position(5, 1);

        run.Wait();

        Assert.Equal(TileKind.TrapSprung, run.Map[new Position(2, 1)]);
        Assert.True(goblin.Health < goblin.MaxHealth);
    }

    [Fact]
    public void TrapwiseShowsAnArmedTrapInView()
    {
        Assert.True(Arena(Perk.Trapwise).CanSeeTrapAt(new Position(2, 1)));
        Assert.False(Arena(perk: null).CanSeeTrapAt(new Position(2, 1)));
        Assert.False(Arena(Perk.Trapwise).CanSeeTrapAt(new Position(3, 1)));
    }

    [Fact]
    public void TrapwiseShowsNothingOutOfView()
    {
        Run run = Arena(Perk.Trapwise);
        run.Player.Position = new Position(18, 1);

        run.Wait();

        Assert.False(run.CanSeeTrapAt(new Position(2, 1)));
    }

    [Theory]
    [InlineData(null, 9, true)]
    [InlineData(Perk.Muffled, 9, false)]
    [InlineData(Perk.Muffled, 8, true)]
    public void MuffledShortensTheCall(Perk? perk, int goblinAt, bool hears)
    {
        Monster howler = new(new Position(2, 2), maxHealth: 10, power: 0, defence: 0)
        {
            Glyph = 'h',
            Name = "a howler",
            Behaviour = MonsterBehaviour.Howler,
            AggroRadius = 20,
            CoinReward = 0,
        };
        Monster goblin = new(new Position(goblinAt, 2), maxHealth: 10, power: 0, defence: 0)
        {
            Glyph = 'g',
            Name = "a goblin",
            Behaviour = MonsterBehaviour.Chaser,
            AggroRadius = 0,
            CoinReward = 0,
        };
        Run run = Arena(perk, [howler, goblin]);

        run.Wait();

        Assert.Equal(hears, goblin.IsAlerted);
    }

    [Theory]
    [InlineData(null, 2, 2, 0)]
    [InlineData(Perk.Lunge, 2, 2, 2)]
    [InlineData(Perk.Lunge, 1, 2, 0)]
    public void LungeHitsHarderOnADiagonalOnly(Perk? perk, int x, int y, int extra)
    {
        Monster goblin = Target(new Position(x, y));
        Run run = Arena(perk, [goblin]);

        run.Move(goblin.Position - run.Player.Position);

        Assert.Equal(run.Player.Power + extra, goblin.MaxHealth - goblin.Health);
    }

    [Theory]
    [InlineData(null, 3)]
    [InlineData(Perk.Scrounger, 6)]
    public void ScroungerDoublesACoinOnTheFloor(Perk? perk, int worth)
    {
        Run run = Arena(perk, items: [Item.Coin(new Position(1, 2), value: 3)]);

        run.Move(Directions.South);

        Assert.Equal(worth, run.Player.Coins);
    }

    [Theory]
    [InlineData(null, 10)]
    [InlineData(Perk.Bloodlust, 12)]
    public void BloodlustHealsForAKill(Perk? perk, int health)
    {
        Run run = Arena(perk, [Target(new Position(1, 2), health: 1)]);
        run.Player.TakeDamage(run.Player.Health - 10);

        run.Move(Directions.South);

        Assert.Empty(run.Monsters);
        Assert.Equal(health, run.Player.Health);
    }

    [Fact]
    public void BloodlustDoesNotHealForATrapKill()
    {
        Run run = Arena(Perk.Bloodlust, [Target(new Position(1, 1), health: 1)]);
        run.Player.Position = new Position(5, 1);
        run.Player.TakeDamage(5);
        int before = run.Player.Health;

        run.Wait();

        Assert.Empty(run.Monsters);
        Assert.Equal(before, run.Player.Health);
    }
}
