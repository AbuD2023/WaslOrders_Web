using WaslOrders.Domain.Entities;

namespace WaslOrders.Application.Interfaces;

/// <summary>
/// Repository contract implemented by Infrastructure to supply Wasl orders.
/// </summary>
public interface IOrdersRepository
{
    Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken cancellationToken = default);
}
