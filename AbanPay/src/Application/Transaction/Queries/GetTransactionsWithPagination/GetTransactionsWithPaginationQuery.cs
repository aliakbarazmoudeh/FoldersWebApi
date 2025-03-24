using AbanPay.Application.Common.DTOs;
using AbanPay.Application.Order.Queries.GetOrdersByAccountIdWithPagination;

namespace AbanPay.Application.Transaction.Queries.GetTransactionsWithPagination;

public record GetTransactionsWithPaginationQuery : IRequest<PaginatedList<GetTransactionsWithPaginationDto>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}
