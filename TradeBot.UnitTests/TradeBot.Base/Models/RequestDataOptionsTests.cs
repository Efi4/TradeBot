using NUnit.Framework;
using AutoFixture.NUnit3;
using TradeBot.Base.Models;
using FluentAssertions;
using System.Collections.Generic;

namespace TradeBot.UnitTests.TradeBot.Base.Models;

[TestFixture]
public class RequestDataOptionsTests
{
    [Test]
    [AutoData]
    public void Ctor_PropertiesSet_SamePropertiesGet(
        string baseUrl,
        string baseBatchUrl,
        string baseLawsUrl,
        Dictionary<string, string> httpHeaders)
    {
        var sut = new RequestDataOptions
        {
            BaseUrl = baseUrl,
            BaseBatchUrl = baseBatchUrl,
            BaseLawsUrl = baseLawsUrl,
            HttpHeadersDictionary = httpHeaders
        };

        sut.BaseUrl.Should().Be(baseUrl);
        sut.BaseBatchUrl.Should().Be(baseBatchUrl);
        sut.BaseLawsUrl.Should().Be(baseLawsUrl);
        sut.HttpHeadersDictionary.Should().BeEquivalentTo(httpHeaders);
    }
}
