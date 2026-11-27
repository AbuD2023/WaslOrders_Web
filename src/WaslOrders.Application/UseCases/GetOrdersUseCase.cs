using WaslOrders.Application.Common;
using WaslOrders.Application.DTOs;
using WaslOrders.Application.Interfaces;

namespace WaslOrders.Application.UseCases;

public sealed record GetOrdersQuery(
    string? Search = null,
    string SortBy = "date",
    string SortDir = "desc");

/// <summary>
/// Application use case encapsulating fetching, Arabic customer search, and sorting by date or amount.
/// </summary>
public sealed class GetOrdersUseCase(IOrdersRepository ordersRepository)
{
    public async Task<IReadOnlyList<OrderViewDto>> ExecuteAsync(
        GetOrdersQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        query ??= new GetOrdersQuery();
        var orders = await ordersRepository.GetAllAsync(cancellationToken);

        IEnumerable<Domain.Entities.Order> filtered = orders;

        var normalizedSearch = ArabicTextNormalizer.Normalize(query.Search);
        if (!string.IsNullOrEmpty(normalizedSearch))
        {
            filtered = filtered.Where(order =>
                ArabicTextNormalizer.Normalize(order.Customer).Contains(
                    normalizedSearch,
                    StringComparison.Ordinal));
        }

        var isAscending = string.Equals(query.SortDir, "asc", StringComparison.OrdinalIgnoreCase);
        var sortByAmount = string.Equals(query.SortBy, "amount", StringComparison.OrdinalIgnoreCase);

        filtered = (sortByAmount, isAscending) switch
        {
            (true, true) => filtered.OrderBy(o => o.Total).ThenByDescending(o => o.CreatedAt),
            (true, false) => filtered.OrderByDescending(o => o.Total).ThenByDescending(o => o.CreatedAt),
            (false, true) => filtered.OrderBy(o => o.CreatedAt),
            (false, false) => filtered.OrderByDescending(o => o.CreatedAt)
        };

        return filtered.Select(OrderViewDto.FromEntity).ToList();
    }
}
