namespace AbanPay.Application.Transaction.Queries.GetTransactionByAccountId;

public class GetTransactionByAccountIdQuery : IRequest<PaginatedList<PanelTransaction>>
{
    public required int AccountId { get; init; }
    public required int PageNumber { get; init; }
    public required int PageSize { get; init; }
}
