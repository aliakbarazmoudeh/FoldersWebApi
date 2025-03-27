using AbanPay.Application.Common.DTOs.Order;

namespace AbanPay.Application.Order.Queries.GetOrders;

public record GetOrdersQuery : IRequest<PaginatedList<GetOrdersDto>>
{
    public required int PageNumber { get; init; } = 1;
    public required int PageSize { get; init; } = 15;
}
