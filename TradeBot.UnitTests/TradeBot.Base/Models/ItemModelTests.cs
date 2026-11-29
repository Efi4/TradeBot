using NUnit.Framework;
using AutoFixture.NUnit3;
using TradeBot.Base.Models;
using FluentAssertions;
using System.Collections.Generic;

namespace TradeBot.UnitTests.TradeBot.Base.Models;

[TestFixture]
public class ItemModelTests
{
    [Test]
    [AutoData]
    public void Ctor_PropertiesSet_SamePropertiesGet(
        string id, string itemCode, Dictionary<string, int> skills)
    {
        var sut = new ItemModel
        {
            Id = id,
            ItemCode = itemCode,
            Skills = skills
        };

        sut.Id.Should().Be(id);
        sut.ItemCode.Should().Be(itemCode);
        sut.Skills.Should().BeEquivalentTo(skills);
    }
}
