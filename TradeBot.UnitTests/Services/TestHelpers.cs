using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using TradeBot.Data.Contexts;

namespace TradeBot.UnitTests.Services;

internal static class TestHelpers
{
    public static TradingDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<TradingDbContext>()
            .UseInMemoryDatabase($"TradeBotTests-{Guid.NewGuid()}")
            .Options;
        return new TradingDbContext(options);
    }

    public static IOptions<T> Options<T>(T value) where T : class => Microsoft.Extensions.Options.Options.Create(value);

    public static void SetPrivateField(object target, string fieldName, object value)
    {
        var field = target.GetType().GetField(fieldName,
            System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic);
        field?.SetValue(target, value);
    }
}

internal sealed class RecordingHttpMessageHandler(Func<HttpRequestMessage, Task<HttpResponseMessage>> responder) : HttpMessageHandler
{
    public readonly System.Collections.Generic.List<HttpRequestMessage> Requests = [];

    public RecordingHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder)
        : this(request => Task.FromResult(responder(request)))
    {
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Requests.Add(request);
        return await responder(request);
    }
}
