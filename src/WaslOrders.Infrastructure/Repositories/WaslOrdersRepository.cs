using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using WaslOrders.Application.Interfaces;
using WaslOrders.Domain.Entities;
using WaslOrders.Domain.Exceptions;
using WaslOrders.Infrastructure.Models;

namespace WaslOrders.Infrastructure.Repositories;

/// <summary>
/// HTTP-backed repository fetching sample Wasl orders from the configured JSON feed.
/// </summary>
public sealed class WaslOrdersRepository(
    HttpClient httpClient,
    IConfiguration configuration,
    ILogger<WaslOrdersRepository> logger) : IOrdersRepository
{
    private const string DefaultFeedUrl = "https://evancode.dev/task-files/wasl-orders.json";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var feedUrl = configuration["OrdersFeed:Url"];
        if (string.IsNullOrWhiteSpace(feedUrl))
        {
            feedUrl = DefaultFeedUrl;
        }

        try
        {
            using var response = await httpClient.GetAsync(feedUrl, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("Orders feed responded with HTTP {StatusCode}", response.StatusCode);
                throw new OrdersFetchException(
                    $"تعذّر تحميل الطلبات من المصدر (رمز الحالة {(int)response.StatusCode}).");
            }

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            var payload = await JsonSerializer.DeserializeAsync<WaslOrdersFeedApiModel>(
                stream,
                JsonOptions,
                cancellationToken);

            if (payload?.Orders is null || payload.Orders.Count == 0)
            {
                throw new OrdersFetchException("لم يتم العثور على طلبات في البيانات المستلمة.");
            }

            return payload.Orders.Select(model => model.ToDomainEntity()).ToList();
        }
        catch (OrdersFetchException)
        {
            throw;
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning(ex, "Orders feed request timed out");
            throw new OrdersFetchException(
                "انتهت مهلة الاتصال أثناء تحميل الطلبات. تأكد من اتصالك وأعد المحاولة.",
                ex);
        }
        catch (HttpRequestException ex)
        {
            logger.LogWarning(ex, "Network error while requesting orders feed");
            throw new OrdersFetchException(
                "تعذّر الاتصال بمصدر الطلبات حالياً. تحقّق من الشبكة وأعد المحاولة.",
                ex);
        }
        catch (JsonException ex)
        {
            logger.LogError(ex, "Malformed JSON received from orders feed");
            throw new OrdersFetchException(
                "تعذّر قراءة بيانات الطلبات بسبب تنسيق غير صالح.",
                ex);
        }
    }
}
