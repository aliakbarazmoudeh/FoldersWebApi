namespace AbanPay.Application.Transaction.Queries.GetTransactionByAccountId;

public class GetTransactionByAccountIdQuery : IRequest<PaginatedList<GetTransactionByAccountIdDto>>
{
    public required int AccountId { get; init; }
    public required int PageNumber { get; init; } = 1;
    public required int PageSize { get; init; } = 15;
}
