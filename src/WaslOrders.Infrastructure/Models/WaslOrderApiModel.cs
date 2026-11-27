using System.Text.Json.Serialization;
using WaslOrders.Domain.Entities;

namespace WaslOrders.Infrastructure.Models;

internal sealed class WaslOrdersFeedApiModel
{
    [JsonPropertyName("orders")]
    public List<WaslOrderApiModel> Orders { get; init; } = [];
}

internal sealed class WaslOrderApiModel
{
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonPropertyName("customer")]
    public string? Customer { get; init; }

    [JsonPropertyName("total")]
    public decimal Total { get; init; }

    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    [JsonPropertyName("created_at")]
    public string? CreatedAt { get; init; }

    [JsonPropertyName("status")]
    public string? Status { get; init; }

    [JsonPropertyName("status_ar")]
    public string? StatusAr { get; init; }

    public Order ToDomainEntity()
    {
        var parsedStatus = Order.ParseStatus(Status);
        var rawDate = CreatedAt ?? string.Empty;
        var parsedDate = DateTimeOffset.TryParse(rawDate, out var dt)
            ? dt
            : DateTimeOffset.MinValue;
        var arabicStatus = string.IsNullOrWhiteSpace(StatusAr)
            ? Order.DefaultArabicLabel(parsedStatus)
            : StatusAr.Trim();

        return new Order
        {
            Id = Id?.Trim() ?? string.Empty,
            Customer = Customer?.Trim() ?? string.Empty,
            Total = Total,
            Currency = string.IsNullOrWhiteSpace(Currency) ? "YER" : Currency.Trim(),
            CreatedAtRaw = rawDate,
            CreatedAt = parsedDate,
            Status = parsedStatus,
            StatusAr = arabicStatus
        };
    }
}
