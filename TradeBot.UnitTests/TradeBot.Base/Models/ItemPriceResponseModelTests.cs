using NUnit.Framework;
using AutoFixture.NUnit3;
using TradeBot.Base.Models;
using FluentAssertions;

namespace TradeBot.UnitTests.TradeBot.Base.Models;

[TestFixture]
public class ItemPriceResponseModelTests
{
    [Test]
    [AutoData]
    public void Ctor_PropertiesSet_SamePropertiesGet(string itemName, decimal price, string stats)
    {
        var sut = new ItemPriceResponseModel
        {
            ItemName = itemName,
            Price = price,
            Stats = stats
        };

        sut.ItemName.Should().Be(itemName);
        sut.Price.Should().Be(price);
        sut.Stats.Should().Be(stats);
    }
}
