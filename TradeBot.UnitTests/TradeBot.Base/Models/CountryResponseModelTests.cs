using NUnit.Framework;
using TradeBot.Base.Models;
using FluentAssertions;
using System.Collections.Generic;
using System.Text.Json;
using AutoFixture.NUnit3;

namespace TradeBot.UnitTests.TradeBot.Base.Models;

[TestFixture]
public class CountryResponseModelTests
{
    [Test]
    public void CountryResponseModel_PropertiesSet_SamePropertiesGet()
    {
        var result = new CountryGenericDataResultModel
        {
            Data = JsonDocument.Parse("{\"country\":\"test\"}").RootElement
        };

        var sut = new CountryResponseModel { Result = result };

        sut.Result.Should().BeSameAs(result);
    }

    [Test]
    public void CountryGenericDataResultModel_PropertiesSet_SamePropertiesGet()
    {
        var data = JsonDocument.Parse("{\"country\":\"test\"}").RootElement;

        var sut = new CountryGenericDataResultModel { Data = data };

        sut.Data.Should().Be(data);
    }

    [Test, AutoData]
    public void CountryLawsDataModel_PropertiesSet_SamePropertiesGet(string nextCursor)
    {
        var items = new List<LawShortenItemModel>();

        var sut = new CountryLawsDataModel
        {
            Items = items,
            NextCursor = nextCursor
        };

        sut.Items.Should().BeSameAs(items);
        sut.NextCursor.Should().Be(nextCursor);
    }
}
