using NUnit.Framework;
using AutoFixture.NUnit3;
using TradeBot.Base.Models;
using FluentAssertions;

namespace TradeBot.UnitTests.TradeBot.Base.Models;

[TestFixture]
public class CountryLawsResponseModelTests
{
    [Test]
    [AutoData]
    public void CountryLawsResponseModel_PropertiesSet_SamePropertiesGet(
        CountryDataResultModel countryResult,
        CountryCongressResultModel congressResult,
        CountryLawsResultModel lawsResult)
    {
        var sut = new CountryLawsResponseModel
        {
            CountryResult = countryResult,
            CongressResult = congressResult,
            LawsResult = lawsResult
        };

        sut.CountryResult.Should().BeSameAs(countryResult);
        sut.CongressResult.Should().BeSameAs(congressResult);
        sut.LawsResult.Should().BeSameAs(lawsResult);
    }

    [Test]
    [AutoData]
    public void CountryLawsResultModel_PropertiesSet_SamePropertiesGet(CountryLawsDataContainerModel data)
    {
        var sut = new CountryLawsResultModel { Data = data };

        sut.Data.Should().BeSameAs(data);
    }

    [Test]
    [AutoData]
    public void CountryDataResultModel_PropertiesSet_SamePropertiesGet(CountryDataContainerModel data)
    {
        var sut = new CountryDataResultModel { Data = data };

        sut.Data.Should().BeSameAs(data);
    }

    [Test]
    [AutoData]
    public void CountryCongressResultModel_PropertiesSet_SamePropertiesGet(CongressDataContainerModel data)
    {
        var sut = new CountryCongressResultModel { Data = data };

        sut.Data.Should().BeSameAs(data);
    }
}
