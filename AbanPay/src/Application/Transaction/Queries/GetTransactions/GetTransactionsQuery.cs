namespace AbanPay.Application.Transaction.Queries.GetTransactions;

public record GetTransactionsQuery : IRequest<PaginatedList<GetTransactionsDto>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}
