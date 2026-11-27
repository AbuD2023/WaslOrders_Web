namespace WaslOrders.Domain.Entities;

/// <summary>
/// Delivery lifecycle status for a Wasl order.
/// </summary>
public enum OrderStatus
{
    New,
    OnTheWay,
    Delivered
}

/// <summary>
/// Core domain entity representing a Wasl delivery order (zero external dependencies).
/// </summary>
public sealed class Order
{
    public required string Id { get; init; }
    public required string Customer { get; init; }
    public required decimal Total { get; init; }
    public required string Currency { get; init; }
    public required string CreatedAtRaw { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
    public required OrderStatus Status { get; init; }
    public required string StatusAr { get; init; }

    public static OrderStatus ParseStatus(string? rawStatus) =>
        rawStatus?.Trim().ToLowerInvariant() switch
        {
            "on_the_way" => OrderStatus.OnTheWay,
            "delivered" => OrderStatus.Delivered,
            _ => OrderStatus.New
        };

    public static string ToRawStatus(OrderStatus status) =>
        status switch
        {
            OrderStatus.OnTheWay => "on_the_way",
            OrderStatus.Delivered => "delivered",
            _ => "new"
        };

    public static string DefaultArabicLabel(OrderStatus status) =>
        status switch
        {
            OrderStatus.OnTheWay => "في الطريق",
            OrderStatus.Delivered => "تم التوصيل",
            _ => "جديد"
        };
}
