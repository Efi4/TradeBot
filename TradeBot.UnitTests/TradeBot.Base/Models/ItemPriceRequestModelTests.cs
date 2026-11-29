using NUnit.Framework;
using AutoFixture.NUnit3;
using TradeBot.Base.Models;
using FluentAssertions;
using System.Collections.Generic;

namespace TradeBot.UnitTests.TradeBot.Base.Models;

[TestFixture]
public class ItemPriceRequestModelTests
{
    [Test]
    [AutoData]
    public void Ctor_PropertiesSet_SamePropertiesGet(
        string itemCode, Dictionary<string, int> skills)
    {
        var sut = new ItemPriceRequestModel
        {
            ItemCode = itemCode,
            Skills = skills
        };

        sut.ItemCode.Should().Be(itemCode);
        sut.Skills.Should().BeEquivalentTo(skills);
    }
}
