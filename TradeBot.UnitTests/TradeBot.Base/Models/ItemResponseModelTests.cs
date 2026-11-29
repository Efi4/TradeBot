using NUnit.Framework;
using AutoFixture.NUnit3;
using TradeBot.Base.Models;
using FluentAssertions;
using System;

namespace TradeBot.UnitTests.TradeBot.Base.Models;

[TestFixture]
public class ItemResponseModelTests
{
    [Test]
    [AutoData]
    public void Ctor_PropertiesSet_SamePropertiesGet(
        string itemCode, ItemModel item, decimal price, DateTime createdAt)
    {
        var sut = new ItemResponseModel
        {
            ItemCode = itemCode,
            Item = item,
            Price = price,
            CreatedAt = createdAt
        };

        sut.ItemCode.Should().Be(itemCode);
        sut.Item.Should().BeSameAs(item);
        sut.Price.Should().Be(price);
        sut.CreatedAt.Should().Be(createdAt);
    }
}
