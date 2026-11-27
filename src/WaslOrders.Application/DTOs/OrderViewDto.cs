using System.Text.Json.Serialization;
using WaslOrders.Domain.Entities;

namespace WaslOrders.Application.DTOs;

/// <summary>
/// Read-only DTO exposed by the Application layer to Presentation controllers.
/// </summary>
public sealed record OrderViewDto(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("customer")] string Customer,
    [property: JsonPropertyName("total")] decimal Total,
    [property: JsonPropertyName("currency")] string Currency,
    [property: JsonPropertyName("created_at")] string CreatedAt,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("status_ar")] string StatusAr)
{
    public static OrderViewDto FromEntity(Order order) => new(
        order.Id,
        order.Customer,
        order.Total,
        order.Currency,
        order.CreatedAtRaw,
        Order.ToRawStatus(order.Status),
        order.StatusAr);
}
