using AbanPay.Application.Common.DTOs.Transaction;

namespace AbanPay.Application.Transaction.Queries.GetTransactions;

public record GetTransactionsQuery : IRequest<PaginatedList<GetTransactionsQueryDto>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}
