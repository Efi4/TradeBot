using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using NUnit.Framework;
using System.Collections.Generic;
using System.Threading.Tasks;
using TradeBot.Base.Models;
using TradeBot.Base.Objects;
using TradeBot.Core.Services;
using TradeBot.Data.Models;

namespace TradeBot.UnitTests.Services;

[TestFixture]
public class CalculateAveragePriceServiceTests
{
    [Test]
    public async Task CalculateAverageWeaponPricesAsync_NoWeapons_ReturnsEmptyList()
    {
        await using var db = TestHelpers.CreateDbContext();
        var sut = CreateSut(db);

        var result = await sut.CalculateAverageWeaponPricesAsync();

        result.Should().BeEmpty();
    }

    [Test]
    public async Task CalculateAverageWeaponPricesAsync_WithWeapons_CalculatesLowestQuarter()
    {
        await using var db = TestHelpers.CreateDbContext();
        db.Weapons.AddRange(
            new Weapon { Id = "1", Type = WeaponType.Rifle, Attack = 85, Crit = 15, Price = 100m },
            new Weapon { Id = "2", Type = WeaponType.Rifle, Attack = 85, Crit = 15, Price = 200m },
            new Weapon { Id = "3", Type = WeaponType.Rifle, Attack = 85, Crit = 15, Price = 400m },
            new Weapon { Id = "4", Type = WeaponType.Rifle, Attack = 85, Crit = 15, Price = 800m });
        await db.SaveChangesAsync();
        var sut = CreateSut(db);

        var result = await sut.CalculateAverageWeaponPricesAsync();

        result.Should().ContainSingle(p => p.Type == WeaponType.Rifle && p.Attack == 85 && p.Crit == 15);
        result.Should().Contain(p => p.Price == 100m);
    }

    [Test]
    public async Task CalculateAverageArmorPricesAsync_NoArmor_ReturnsEmptyList()
    {
        await using var db = TestHelpers.CreateDbContext();
        var sut = CreateSut(db);

        var result = await sut.CalculateAverageArmorPricesAsync();

        result.Should().BeEmpty();
    }

    [Test]
    public async Task CalculateAverageArmorPricesAsync_WithArmor_CalculatesAverage()
    {
        await using var db = TestHelpers.CreateDbContext();
        db.Armors.AddRange(
            new Armor { Id = "1", Type = ArmorType.Helmet4, Stat = 83, Price = 30m },
            new Armor { Id = "2", Type = ArmorType.Helmet4, Stat = 83, Price = 50m });
        await db.SaveChangesAsync();
        var sut = CreateSut(db);

        var result = await sut.CalculateAverageArmorPricesAsync();

        result.Should().Contain(p => p.Type == ArmorType.Helmet4 && p.Stat == 83 && p.Price == 30m);
    }

    private static CalculateAveragePriceService CreateSut(global::TradeBot.Data.Contexts.TradingDbContext db)
    {
        var options = new StatRangeOptions
        {
            ArmorStatRanges = new List<ArmorStatRange>
            {
                new() { Name = ArmorType.Helmet4, Stats = new Dictionary<string, int> { ["Min"] = 83, ["Max"] = 83 } }
            }
        };
        return new CalculateAveragePriceService(NullLogger<CalculateAveragePriceService>.Instance, db, TestHelpers.Options(options));
    }
}
