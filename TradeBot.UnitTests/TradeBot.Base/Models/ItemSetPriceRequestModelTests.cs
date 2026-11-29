using NUnit.Framework;
using AutoFixture.NUnit3;
using TradeBot.Base.Models;
using FluentAssertions;
using System.Collections.Generic;

namespace TradeBot.UnitTests.TradeBot.Base.Models;

[TestFixture]
public class ItemSetPriceRequestModelTests
{
    [Test]
    [AutoData]
    public void Ctor_PropertiesSet_SamePropertiesGet(
        string itemCode, Dictionary<string, int> skills, decimal price)
    {
        var sut = new ItemSetPriceRequestModel
        {
            ItemCode = itemCode,
            Skills = skills,
            Price = price
        };

        sut.ItemCode.Should().Be(itemCode);
        sut.Skills.Should().BeEquivalentTo(skills);
        sut.Price.Should().Be(price);
    }
}
