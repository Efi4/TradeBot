using NUnit.Framework;
using AutoFixture.NUnit3;
using TradeBot.Base.Models;
using TradeBot.Base.Objects;
using FluentAssertions;
using System.Collections.Generic;

namespace TradeBot.UnitTests.TradeBot.Base.Models;

[TestFixture]
public class StatRangeOptionsTests
{
    [Test]
    [AutoData]
    public void StatRangeOptions_PropertiesSet_SamePropertiesGet(
        List<ArmorStatRange> armorStatRanges)
    {
        var sut = new StatRangeOptions
        {
            ArmorStatRanges = armorStatRanges
        };

        sut.ArmorStatRanges.Should().BeEquivalentTo(armorStatRanges);
    }

    [Test]
    [AutoData]
    public void ArmorStatRange_PropertiesSet_SamePropertiesGet(
        ArmorType name, Dictionary<string, int> stats)
    {
        var sut = new ArmorStatRange
        {
            Name = name,
            Stats = stats
        };

        sut.Name.Should().Be(name);
        sut.Stats.Should().BeEquivalentTo(stats);
    }
}
