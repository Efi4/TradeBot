using NUnit.Framework;
using AutoFixture.NUnit3;
using TradeBot.Base.Models;
using FluentAssertions;
using System;
using System.Collections.Generic;

namespace TradeBot.UnitTests.TradeBot.Base.Models;

[TestFixture]
public class LawShortenItemModelTests
{
    [Test]
    [AutoData]
    public void LawShortenItemModel_PropertiesSet_SamePropertiesGet(
        string text, string status, Votes votes, ShortLawModel law, DateTime createdAt)
    {
        var sut = new LawShortenItemModel
        {
            Text = text,
            Status = status,
            Votes = votes,
            Law = law,
            CreatedAt = createdAt
        };

        sut.Text.Should().Be(text);
        sut.Status.Should().Be(status);
        sut.Votes.Should().BeSameAs(votes);
        sut.Law.Should().BeSameAs(law);
        sut.CreatedAt.Should().Be(createdAt);
    }

    [Test]
    [AutoData]
    public void ShortLawModel_PropertiesSet_SamePropertiesGet(string type, string targetCountry)
    {
        var sut = new ShortLawModel
        {
            Type = type,
            TargetCountry = targetCountry
        };

        sut.Type.Should().Be(type);
        sut.TargetCountry.Should().Be(targetCountry);
    }

    [Test]
    [AutoData]
    public void Votes_PropertiesSet_SamePropertiesGet(
        List<string> accepted, List<string> abstained, List<string> rejected)
    {
        var sut = new Votes
        {
            Accepted = accepted,
            Abstained = abstained,
            Rejected = rejected
        };

        sut.Accepted.Should().BeEquivalentTo(accepted);
        sut.Abstained.Should().BeEquivalentTo(abstained);
        sut.Rejected.Should().BeEquivalentTo(rejected);
    }
}
