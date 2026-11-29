using NUnit.Framework;
using AutoFixture.NUnit3;
using TradeBot.Base.Models;
using FluentAssertions;
using System.Collections.Generic;

namespace TradeBot.UnitTests.TradeBot.Base.Models;

[TestFixture]
public class CountryLawsListOptionsTests
{
    [Test]
    [AutoData]
    public void Ctor_PropertiesSet_SamePropertiesGet(List<string> countriesList, string requestPathHeader)
    {
        var sut = new CountryLawsListOptions
        {
            CountriesList = countriesList,
            RequestPathHeader = requestPathHeader
        };

        sut.CountriesList.Should().BeEquivalentTo(countriesList);
        sut.RequestPathHeader.Should().Be(requestPathHeader);
    }
}
