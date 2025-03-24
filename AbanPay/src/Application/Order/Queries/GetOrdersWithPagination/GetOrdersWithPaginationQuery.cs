using AbanPay.Application.Common.DTOs;

namespace AbanPay.Application.Order.Queries.GetOrdersWithPagination;

public record GetOrdersWithPaginationQuery : IRequest<PaginatedList<GetOrdersIncludeProductDto>>
{
    public required int PageNumber { get; init; } = 1;
    public required int PageSize { get; init; } = 15;
}
