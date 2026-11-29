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
using TradeBot.Base.Models;
using TradeBot.Base.Objects;
using TradeBot.Core.Services;
using TradeBot.Data.Helpers;
using TradeBot.Data.Models;
using System.Text.Json;

namespace TradeBot.UnitTests.Services;

[TestFixture]
public class CheckThePricesServiceTests
{
    private Mock<IAzureStorageHelper> _storage = null!;

    [SetUp]
    public void SetUp() => _storage = new Mock<IAzureStorageHelper>(MockBehavior.Strict);

    [Test]
    public async Task GetItemPriceAsync_Armor_ReturnsAveragePriceAndStats()
    {
        await using var db = TestHelpers.CreateDbContext();
        db.ArmorPrices.Add(new ArmorPrice { Type = ArmorType.Helmet4, Stat = 83, Price = 125m });
        await db.SaveChangesAsync();
        var sut = CreateSut(db);

        var result = await sut.GetItemPriceAsync(new ItemPriceRequestModel
        {
            ItemCode = "helmet4",
            Skills = new Dictionary<string, int> { ["armor"] = 83 }
        });

        result.ItemName.Should().Be("Purple Helmet");
        result.Stats.Should().Be("(83)");
        result.Price.Should().Be(125m);
    }

    [Test]
    public async Task GetItemPriceAsync_Weapon_ReturnsAveragePriceAndStats()
    {
        await using var db = TestHelpers.CreateDbContext();
        db.WeaponPrices.Add(new WeaponPrice { Type = WeaponType.Rifle, Attack = 85, Crit = 15, Price = 90m });
        await db.SaveChangesAsync();
        var sut = CreateSut(db);

        var result = await sut.GetItemPriceAsync(new ItemPriceRequestModel
        {
            ItemCode = "rifle",
            Skills = new Dictionary<string, int>
            {
                ["attack"] = 85,
                ["criticalChance"] = 15
            }
        });

        result.Stats.Should().Be("(85-15)");
        result.Price.Should().Be(90m);
    }

    [Test]
    public void GetItemPriceAsync_InvalidItemCode_Throws()
    {
        using var db = TestHelpers.CreateDbContext();
        var sut = CreateSut(db);

        Func<Task> act = () => sut.GetItemPriceAsync(new ItemPriceRequestModel
        {
            ItemCode = "unknown",
            Skills = new Dictionary<string, int>()
        });

        act.Should().ThrowAsync<Exception>().WithMessage("*Failed to parse item code*");
    }

    [Test]
    public async Task SetItemPriceAsync_ArmorExisting_UpdatesAndReturnsTrue()
    {
        await using var db = TestHelpers.CreateDbContext();
        db.ArmorPrices.Add(new ArmorPrice { Type = ArmorType.Helmet4, Stat = 83, Price = 10m });
        await db.SaveChangesAsync();
        var sut = CreateSut(db);

        var updated = await sut.SetItemPriceAsync(new ItemSetPriceRequestModel
        {
            ItemCode = "helmet4",
            Skills = new Dictionary<string, int> { ["armor"] = 83 },
            Price = 77m
        });

        updated.Should().BeTrue();
        db.ArmorPrices.Should().ContainSingle(p => p.Price == 77m);
    }

    [Test]
    public async Task SetItemPriceAsync_WeaponExisting_UpdatesAndReturnsTrue()
    {
        await using var db = TestHelpers.CreateDbContext();
        db.WeaponPrices.Add(new WeaponPrice { Type = WeaponType.Rifle, Attack = 85, Crit = 15, Price = 10m });
        await db.SaveChangesAsync();
        var sut = CreateSut(db);

        var updated = await sut.SetItemPriceAsync(new ItemSetPriceRequestModel
        {
            ItemCode = "rifle",
            Skills = new Dictionary<string, int> { ["attack"] = 85, ["criticalChance"] = 15 },
            Price = 88m
        });

        updated.Should().BeTrue();
        db.WeaponPrices.Should().ContainSingle(p => p.Type == WeaponType.Rifle && p.Attack == 85 && p.Crit == 15 && p.Price == 88m);
    }

    [Test]
    public async Task SetItemPriceAsync_ArmorMissing_ReturnsFalse()
    {
        await using var db = TestHelpers.CreateDbContext();
        var sut = CreateSut(db);

        var updated = await sut.SetItemPriceAsync(new ItemSetPriceRequestModel
        {
            ItemCode = "helmet4",
            Skills = new Dictionary<string, int> { ["armor"] = 83 },
            Price = 77m
        });

        updated.Should().BeFalse();
    }

    [Test]
    public async Task SetItemPriceAsync_WeaponMissing_ReturnsFalse()
    {
        await using var db = TestHelpers.CreateDbContext();
        var sut = CreateSut(db);

        var updated = await sut.SetItemPriceAsync(new ItemSetPriceRequestModel
        {
            ItemCode = "rifle",
            Skills = new Dictionary<string, int> { ["attack"] = 85, ["criticalChance"] = 15 },
            Price = 77m
        });

        updated.Should().BeFalse();
    }

    [Test]
    public async Task CheckPricesAsync_SkipProcessing_ReturnsSuccessfulEmptyCheck()
    {
        await using var db = TestHelpers.CreateDbContext();
        _storage.Setup(s => s.PushToNotificationsQueueEncodedAsync(It.IsAny<string>())).Returns(Task.CompletedTask);
        var sut = CreateSut(db, new RecordingHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("[{\"result\":{\"data\":{\"items\":[],\"nextCursor\":null}}}]", Encoding.UTF8, "application/json")
        }));

        var result = await sut.CheckPricesAsync(skipProcessing: true);

        result.Success.Should().BeTrue();
        result.ItemsChecked.Should().Be(0);
        result.DealsFound.Should().Be(0);
        _storage.Verify(s => s.PushToNotificationsQueueEncodedAsync(It.IsAny<string>()), Times.Once);
    }

    [Test]
    public async Task CheckPricesAsync_HttpFailure_ReturnsUnsuccessfulResult()
    {
        await using var db = TestHelpers.CreateDbContext();
        _storage.Setup(s => s.PushToNotificationsQueueEncodedAsync(It.IsAny<string>())).Returns(Task.CompletedTask);
        var sut = CreateSut(db, new RecordingHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.BadGateway)
        {
            ReasonPhrase = "Bad Gateway"
        }));

        var result = await sut.CheckPricesAsync(skipProcessing: true);

        result.Success.Should().BeFalse();
        result.Messages.Should().Contain(m => m.Contains("Request to host indicates no success"));
        _storage.Verify(s => s.PushToNotificationsQueueEncodedAsync(It.Is<string>(m => m.Contains("BadGateway"))), Times.AtLeastOnce);
    }

    [Test]
    public async Task CheckPricesAsync_WithLowPricedWeaponAndProcessing_PushesTradeDeal()
    {
        await using var db = TestHelpers.CreateDbContext();
        db.WeaponPrices.Add(new WeaponPrice { Type = WeaponType.Rifle, Attack = 85, Crit = 15, Price = 100m });
        await db.SaveChangesAsync();
        _storage.Setup(s => s.PushToTradeDealsQueueEncodedAsync(It.IsAny<EquipmentQueueMessageModel>())).Returns(Task.CompletedTask);
        _storage.Setup(s => s.PushToNotificationsQueueEncodedAsync(It.IsAny<string>())).Returns(Task.CompletedTask);

        var handler = new RecordingHttpMessageHandler(async request =>
        {
            var body = await request.Content!.ReadAsStringAsync();
            var hasItem = body.Contains("rifle", StringComparison.OrdinalIgnoreCase);
            var createdAt = DateTime.UtcNow;
            object payload = hasItem
                ? new[]
                {
                    new
                    {
                        result = new
                        {
                            data = new
                            {
                                items = new[]
                                {
                                    new
                                    {
                                        itemCode = "rifle",
                                        item = new
                                        {
                                            _id = "weapon-1",
                                            code = "rifle",
                                            Skills = new Dictionary<string, int> { ["attack"] = 85, ["criticalChance"] = 15 }
                                        },
                                        price = 50m,
                                        CreatedAt = createdAt
                                    }
                                },
                                nextCursor = (string?)null
                            }
                        }
                    }
                }
                : new[]
                {
                    new
                    {
                        result = new
                        {
                            data = new { items = Array.Empty<object>(), nextCursor = (string?)null }
                        }
                    }
                };
            var json = JsonSerializer.Serialize(payload);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
        });
        var sut = CreateSut(db, handler);

        var result = await sut.CheckPricesAsync(skipProcessing: false);

        result.Success.Should().BeTrue();
        result.DealsFound.Should().Be(1);
        _storage.Verify(s => s.PushToTradeDealsQueueEncodedAsync(It.Is<EquipmentQueueMessageModel>(m => m.Price == 50m)), Times.Once);
    }

    [Test]
    public async Task CheckPricesAsync_WithLowPricedArmorAndProcessing_PushesTradeDeal()
    {
        await using var db = TestHelpers.CreateDbContext();
        db.ArmorPrices.Add(new ArmorPrice { Type = ArmorType.Helmet4, Stat = 83, Price = 100m });
        await db.SaveChangesAsync();
        _storage.Setup(s => s.PushToTradeDealsQueueEncodedAsync(It.IsAny<EquipmentQueueMessageModel>())).Returns(Task.CompletedTask);
        _storage.Setup(s => s.PushToNotificationsQueueEncodedAsync(It.IsAny<string>())).Returns(Task.CompletedTask);

        var handler = new RecordingHttpMessageHandler(async request =>
        {
            var body = await request.Content!.ReadAsStringAsync();
            var hasItem = body.Contains("helmet4", StringComparison.OrdinalIgnoreCase);
            var payload = CreateMarketPayload(hasItem,
                "helmet4", "armor-1", new Dictionary<string, int> { ["criticalDamages"] = 83 }, 50m);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
            };
        });
        var sut = CreateSut(db, handler);

        var result = await sut.CheckPricesAsync(skipProcessing: false);

        result.Success.Should().BeTrue();
        result.DealsFound.Should().Be(1);
        _storage.Verify(s => s.PushToTradeDealsQueueEncodedAsync(It.Is<EquipmentQueueMessageModel>(m =>
            m.Name == "Purple Helmet" && m.Price == 50m)), Times.Once);
    }

    private static object CreateMarketPayload(bool hasItem, string itemCode, string itemId,
        Dictionary<string, int> skills, decimal price)
    {
        if (!hasItem)
        {
            return new[]
            {
                new
                {
                    result = new
                    {
                        data = new { items = Array.Empty<object>(), nextCursor = (string?)null }
                    }
                }
            };
        }

        return new[]
        {
            new
            {
                result = new
                {
                    data = new
                    {
                        items = new[]
                        {
                            new
                            {
                                itemCode,
                                item = new
                                {
                                    _id = itemId,
                                    code = itemCode,
                                    Skills = skills
                                },
                                price,
                                CreatedAt = DateTime.UtcNow
                            }
                        },
                        nextCursor = (string?)null
                    }
                }
            }
        };
    }

    private CheckThePricesService CreateSut(global::TradeBot.Data.Contexts.TradingDbContext db, HttpMessageHandler? handler = null)
    {
        handler ??= new RecordingHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("[]", Encoding.UTF8, "application/json")
        });
        var options = new RequestDataOptions
        {
            BaseUrl = "https://example.test/market",
            BaseBatchUrl = "https://example.test/batch",
            BaseLawsUrl = "https://example.test/laws",
            HttpHeadersDictionary = new Dictionary<string, string>
            {
                ["Cookie"] = "session=test-cookie",
                ["User-Agent"] = "TradeBotTests"
            }
        };
        var service = new CheckThePricesService(
            NullLogger<CheckThePricesService>.Instance,
            new HttpClient(handler),
            TestHelpers.Options(options),
            db,
            _storage.Object);
        TestHelpers.SetPrivateField(service, "_httpClient", new HttpClient(handler));
        return service;
    }
}
