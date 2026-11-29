using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using NUnit.Framework;
using TradeBot.Base.Objects;
using TradeBot.Data.Models;

namespace TradeBot.UnitTests.Services;

[TestFixture]
public class TradingDbContextTests
{
    [Test]
    public void Model_ConfiguresEntityKeysAndTableNames()
    {
        using var db = TestHelpers.CreateDbContext();

        var model = db.Model;

        model.FindEntityType(typeof(WeaponPrice))!.FindPrimaryKey()!.Properties
            .Should().HaveCount(3)
            .And.Contain(p => p.Name == "Type" || p.Name == "Attack" || p.Name == "Crit");
        model.FindEntityType(typeof(ArmorPrice))!.FindPrimaryKey()!.Properties
            .Should().HaveCount(2);
        model.FindEntityType(typeof(Weapon))!.FindPrimaryKey()!.Properties
            .Should().ContainSingle(p => p.Name == "Id");
        model.FindEntityType(typeof(Armor))!.FindPrimaryKey()!.Properties
            .Should().ContainSingle(p => p.Name == "Id");
        model.FindEntityType(typeof(Weapon))!.GetTableName().Should().Be("Weapons");
        model.FindEntityType(typeof(Armor))!.GetTableName().Should().Be("Armors");
    }

    [Test]
    public async Task DbSets_SaveAndReadEquipmentEntities()
    {
        await using var db = TestHelpers.CreateDbContext();
        db.Weapons.Add(new Weapon
        {
            Id = "weapon-1",
            Type = WeaponType.Rifle,
            Attack = 85,
            Crit = 15,
            Price = 100m
        });
        db.Armors.Add(new Armor
        {
            Id = "armor-1",
            Type = ArmorType.Helmet4,
            Stat = 83,
            Price = 50m
        });

        await db.SaveChangesAsync();

        (await db.Weapons.CountAsync()).Should().Be(1);
        (await db.Armors.CountAsync()).Should().Be(1);
    }
}
