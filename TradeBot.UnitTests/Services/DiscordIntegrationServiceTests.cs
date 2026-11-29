using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using NUnit.Framework;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using TradeBot.Base.Models;
using TradeBot.Core.Services;

namespace TradeBot.UnitTests.Services;

[TestFixture]
public class DiscordIntegrationServiceTests
{
    [Test]
    public async Task PostMessageInDedicatedChannelAsync_PostsFormattedEquipmentMessage()
    {
        var handler = new RecordingHttpMessageHandler(request => new HttpResponseMessage(HttpStatusCode.NoContent));
        var sut = CreateSut(handler);
        var equipment = new EquipmentQueueMessageModel
        {
            Name = "Blue Rifle",
            Skills = "85-15",
            Price = 75m,
            Margin = 25m,
            CreatedAt = System.DateTime.UtcNow,
            Url = "https://example.test/item"
        };

        await sut.PostMessageInDedicatedChannelAsync(equipment);

        handler.Requests.Should().ContainSingle();
        handler.Requests[0].Method.Should().Be(HttpMethod.Post);
        handler.Requests[0].RequestUri!.ToString().Should().Be("https://discord.test/equipment");
        var body = await handler.Requests[0].Content!.ReadAsStringAsync();
        body.Should().Contain("Blue Rifle");
        body.Should().Contain("75");
        body.Should().Contain("https://example.test/item");
    }

    [Test]
    public async Task PostNotificationMessageInDedicatedChannelAsync_PostsToNotificationsWebhook()
    {
        var handler = new RecordingHttpMessageHandler(request => new HttpResponseMessage(HttpStatusCode.OK));
        var sut = CreateSut(handler);

        await sut.PostNotificationMessageInDedicatedChannelAsync("test notification");

        handler.Requests[0].RequestUri!.ToString().Should().Be("https://discord.test/notifications");
        var body = await handler.Requests[0].Content!.ReadAsStringAsync();
        body.Should().Contain("test notification");
    }

    [Test]
    public async Task PostRegionTransferNotificationMessageInDedicatedChannelAsync_PostsToRegionWebhook()
    {
        var handler = new RecordingHttpMessageHandler(request => new HttpResponseMessage(HttpStatusCode.OK));
        var sut = CreateSut(handler);

        await sut.PostRegionTransferNotificationMessageInDedicatedChannelAsync("region transfer");

        handler.Requests[0].RequestUri!.ToString().Should().Be("https://discord.test/regions");
        var body = await handler.Requests[0].Content!.ReadAsStringAsync();
        body.Should().Contain("region transfer");
    }

    [Test]
    public async Task PostNeighbourLawNotificationMessageInDedicatedChannelAsync_PostsToNeighbourWebhook()
    {
        var handler = new RecordingHttpMessageHandler(request => new HttpResponseMessage(HttpStatusCode.BadRequest));
        var sut = CreateSut(handler);

        await sut.PostNeighbourLawNotificationMessageInDedicatedChannelAsync("neighbour law");

        handler.Requests[0].RequestUri!.ToString().Should().Be("https://discord.test/neighbours");
        var body = await handler.Requests[0].Content!.ReadAsStringAsync();
        body.Should().Contain("neighbour law");
    }

    private static DiscordIntegrationService CreateSut(HttpMessageHandler handler)
    {
        var options = new DiscordIntegrationOptions
        {
            WebHookUrl = "https://discord.test/equipment",
            NotificationsWebHookUrl = "https://discord.test/notifications",
            RegionTransferNotificationWebHookUrl = "https://discord.test/regions",
            NeighbourLawNotificationWebHookUrl = "https://discord.test/neighbours"
        };
        return new DiscordIntegrationService(
            NullLogger<DiscordIntegrationService>.Instance,
            new HttpClient(handler),
            TestHelpers.Options(options));
    }
}
