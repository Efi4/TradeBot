using NUnit.Framework;
using AutoFixture.NUnit3;
using TradeBot.Base.Models;
using FluentAssertions;
using System.Collections.Generic;

namespace TradeBot.UnitTests.TradeBot.Base.Models;

[TestFixture]
public class ItemMarketResponseModelTests
{
    [Test]
    [AutoData]
    public void ItemMarketResponseModel_PropertiesSet_SamePropertiesGet(ItemMarketResultModel result)
    {
        var sut = new ItemMarketResponseModel { Result = result };

        sut.Result.Should().BeSameAs(result);
    }

    [Test]
    [AutoData]
    public void ItemMarketResultModel_PropertiesSet_SamePropertiesGet(ItemMarketDataContainerModel data)
    {
        var sut = new ItemMarketResultModel { Data = data };

        sut.Data.Should().BeSameAs(data);
    }

    [Test]
    [AutoData]
    public void ItemMarketDataContainerModel_PropertiesSet_SamePropertiesGet(
        List<ItemResponseModel> items, string nextCursor)
    {
        var sut = new ItemMarketDataContainerModel
        {
            ItemsModel = items,
            NextCursor = nextCursor
        };

        sut.ItemsModel.Should().BeEquivalentTo(items);
        sut.NextCursor.Should().Be(nextCursor);
    }
}
