using RogueBit.Core;
using RogueBit.Core.Entities;
using RogueBit.Core.Items;
using RogueBit.Core.Saves;
using Xunit;

namespace RogueBit.Core.Tests;

public class FullPackSaveTests
{
    [Theory]
    [InlineData(14)]
    [InlineData(15)]
    [InlineData(16)]
    public void TheEquipmentComesBackHoweverFullThePackIs(int carried)
    {
        Run run = new(seed: 2);
        Position here = run.Player.Position;
        Item sword = Item.Weapon(here, "a short sword", 2);
        Item shirt = Item.Armour(here, "a chain shirt", 2);

        run.Inventory.TryAdd(sword);
        run.Inventory.TryEquip(sword);
        run.Inventory.TryAdd(shirt);
        run.Inventory.TryEquip(shirt);
        for (int i = 0; i < carried; i++) Assert.True(run.Inventory.TryAdd(Item.Potion(here)));

        Run resumed = RunSerialiser.Restore(RunSerialiser.Capture(run));

        Assert.Equal(carried, resumed.Inventory.Items.Count);
        Assert.Equal(
            ("a short sword", "a chain shirt"),
            (resumed.Inventory.Weapon?.Name, resumed.Inventory.Armour?.Name));
    }
}
