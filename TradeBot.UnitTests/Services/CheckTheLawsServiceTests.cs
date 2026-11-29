using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using TradeBot.Base;
using TradeBot.Base.Models;
using TradeBot.Core.Services;
using TradeBot.Data.Helpers;

namespace TradeBot.UnitTests.Services;

[TestFixture]
public class CheckTheLawsServiceTests
{
    [Test]
    public async Task CheckTheLawsAsync_NoConfiguredCountries_SendsSummaryAndDoesNotCallApi()
    {
        await using var db = TestHelpers.CreateDbContext();
        var storage = new Mock<IAzureStorageHelper>(MockBehavior.Strict);
        storage.Setup(s => s.PushToNotificationsQueueEncodedAsync(It.IsAny<string>())).Returns(Task.CompletedTask);
        var handler = new RecordingHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK));
        var sut = CreateSut(db, storage, handler, new List<string>());

        await sut.CheckTheLawsAsync();

        handler.Requests.Should().BeEmpty();
        storage.Verify(s => s.PushToNotificationsQueueEncodedAsync(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public async Task CheckTheLawsAsync_RegionTransferLaw_PushesRegionNotification()
    {
        await using var db = TestHelpers.CreateDbContext();
        var storage = new Mock<IAzureStorageHelper>(MockBehavior.Strict);
        storage.Setup(s => s.PushToRegionTransferNotificationsQueueEncodedAsync(It.IsAny<string>())).Returns(Task.CompletedTask);
        storage.Setup(s => s.PushToNotificationsQueueEncodedAsync(It.IsAny<string>())).Returns(Task.CompletedTask);
        var json = "[{\"result\":{\"data\":{\"items\":[{\"status\":\"active\",\"votes\":{\"accept\":[\"a\"],\"abstain\":[],\"reject\":[]},\"data\":{\"type\":\"transfer_region\",\"targetCountry\":\"6813b6d446e731854c7ac7ae\"},\"createdAt\":\"" + DateTime.UtcNow.ToString("O") + "\"}]}}}]";
        var handler = new RecordingHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        });
        var sut = CreateSut(db, storage, handler, new List<string> { "6813b6d546e731854c7ac865" });

        await sut.CheckTheLawsAsync();

        storage.Verify(s => s.PushToRegionTransferNotificationsQueueEncodedAsync(It.Is<string>(m => m.Contains("Region transfer detected"))), Times.Once);
        storage.Verify(s => s.PushToNotificationsQueueEncodedAsync(It.Is<string>(m => m.Contains("Law check was completed"))), Times.Once);
    }

    [Test]
    public async Task CheckTheNeighboursLawsAsync_TargetedLaw_PushesNeighbourNotification()
    {
        await using var db = TestHelpers.CreateDbContext();
        var storage = new Mock<IAzureStorageHelper>(MockBehavior.Strict);
        storage.Setup(s => s.PushToTargetedLawsNotificationsQueueEncodedAsync(It.IsAny<string>())).Returns(Task.CompletedTask);
        storage.Setup(s => s.PushToNotificationsQueueEncodedAsync(It.IsAny<string>())).Returns(Task.CompletedTask);
        var json = "[{\"result\":{\"data\":{\"items\":[{\"status\":\"active\",\"votes\":{\"accept\":[\"a\",\"b\"],\"abstain\":[],\"reject\":[]},\"data\":{\"type\":\"declare_war\",\"targetCountry\":\"6813b6d546e731854c7ac865\"},\"createdAt\":\"" + DateTime.UtcNow.ToString("O") + "\"}]}}}]";
        var handler = new RecordingHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        });
        var sut = CreateSut(db, storage, handler, new List<string>());

        await sut.CheckTheNeighboursLawsAsync();

        storage.Verify(s => s.PushToTargetedLawsNotificationsQueueEncodedAsync(It.Is<string>(m => m.Contains("Neighbour law detected") && m.Contains("Votes: 2"))), Times.AtLeastOnce);
        storage.Verify(s => s.PushToNotificationsQueueEncodedAsync(It.Is<string>(m => m.Contains("Neighbours law check was completed"))), Times.Once);
    }

    [Test]
    public async Task CheckTheLawsAsync_OldRegionTransferLaw_DoesNotPushRegionNotification()
    {
        await using var db = TestHelpers.CreateDbContext();
        var storage = new Mock<IAzureStorageHelper>(MockBehavior.Strict);
        storage.Setup(s => s.PushToNotificationsQueueEncodedAsync(It.IsAny<string>())).Returns(Task.CompletedTask);
        var json = "[{\"result\":{\"data\":{\"items\":[{\"status\":\"active\",\"votes\":{\"accept\":[\"a\"],\"abstain\":[],\"reject\":[]},\"data\":{\"type\":\"transfer_region\",\"targetCountry\":\"6813b6d446e731854c7ac7ae\"},\"createdAt\":\"" + DateTime.UtcNow.AddHours(-1).ToString("O") + "\"}]}}}]";
        var handler = new RecordingHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        });
        var sut = CreateSut(db, storage, handler, new List<string> { "6813b6d546e731854c7ac865" });

        await sut.CheckTheLawsAsync();

        storage.Verify(s => s.PushToRegionTransferNotificationsQueueEncodedAsync(It.IsAny<string>()), Times.Never);
        storage.Verify(s => s.PushToNotificationsQueueEncodedAsync(It.Is<string>(m => m.Contains("Law check was completed"))), Times.Once);
    }

    [Test]
    public async Task CheckTheNeighboursLawsAsync_LawNotTargetingHome_DoesNotPushNeighbourNotification()
    {
        await using var db = TestHelpers.CreateDbContext();
        var storage = new Mock<IAzureStorageHelper>(MockBehavior.Strict);
        storage.Setup(s => s.PushToNotificationsQueueEncodedAsync(It.IsAny<string>())).Returns(Task.CompletedTask);
        var json = "[{\"result\":{\"data\":{\"items\":[{\"status\":\"active\",\"votes\":{\"accept\":[\"a\"],\"abstain\":[],\"reject\":[]},\"data\":{\"type\":\"declare_war\",\"targetCountry\":\"6813b6d446e731854c7ac7ae\"},\"createdAt\":\"" + DateTime.UtcNow.ToString("O") + "\"}]}}}]";
        var handler = new RecordingHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        });
        var sut = CreateSut(db, storage, handler, new List<string>());

        await sut.CheckTheNeighboursLawsAsync();

        storage.Verify(s => s.PushToTargetedLawsNotificationsQueueEncodedAsync(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public async Task CheckTheLawsAsync_MalformedJson_ReturnsSummaryWithoutNotification()
    {
        await using var db = TestHelpers.CreateDbContext();
        var storage = new Mock<IAzureStorageHelper>(MockBehavior.Strict);
        storage.Setup(s => s.PushToNotificationsQueueEncodedAsync(It.IsAny<string>())).Returns(Task.CompletedTask);
        var handler = new RecordingHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("not-valid-json", Encoding.UTF8, "application/json")
        });
        var sut = CreateSut(db, storage, handler, new List<string> { "6813b6d546e731854c7ac865" });

        await sut.CheckTheLawsAsync();

        storage.Verify(s => s.PushToRegionTransferNotificationsQueueEncodedAsync(It.IsAny<string>()), Times.Never);
        storage.Verify(s => s.PushToNotificationsQueueEncodedAsync(It.Is<string>(m => m.Contains("Law check was completed") && m.Contains("0 laws checked"))), Times.Once);
    }

    [Test]
    public async Task CheckTheLawsAsync_HttpFailure_PushesFailureNotificationAndSummary()
    {
        await using var db = TestHelpers.CreateDbContext();
        var storage = new Mock<IAzureStorageHelper>(MockBehavior.Strict);
        storage.Setup(s => s.PushToNotificationsQueueEncodedAsync(It.IsAny<string>())).Returns(Task.CompletedTask);
        var handler = new RecordingHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.BadGateway)
        {
            ReasonPhrase = "Bad Gateway"
        });
        var sut = CreateSut(db, storage, handler, new List<string> { "6813b6d546e731854c7ac865" });

        await sut.CheckTheLawsAsync();

        storage.Verify(s => s.PushToNotificationsQueueEncodedAsync(It.Is<string>(m => m.Contains("BadGateway") || m.Contains("502"))), Times.AtLeastOnce);
    }

    private static CheckTheLawsService CreateSut(
        global::TradeBot.Data.Contexts.TradingDbContext db,
        Mock<IAzureStorageHelper> storage,
        HttpMessageHandler handler,
        List<string> countries)
    {
        var requestData = new RequestDataOptions
        {
            BaseUrl = "https://example.test/market",
            BaseBatchUrl = "https://example.test/batch",
            BaseLawsUrl = "https://example.test/laws",
            HttpHeadersDictionary = new Dictionary<string, string>
            {
                ["Cookie"] = "session=test-cookie",
                [Constants.AlternativeHeaders.RequestPathDictionaryKey] = "ignored"
            }
        };
        var countryOptions = new CountryLawsListOptions
        {
            CountriesList = countries,
            RequestPathHeader = "/trpc/country.getCountry?batch=1"
        };
        var service = new CheckTheLawsService(
            NullLogger<CheckTheLawsService>.Instance,
            TestHelpers.Options(requestData),
            TestHelpers.Options(countryOptions),
            db,
            storage.Object);
        TestHelpers.SetPrivateField(service, "_httpClient", new HttpClient(handler));
        return service;
    }
}
