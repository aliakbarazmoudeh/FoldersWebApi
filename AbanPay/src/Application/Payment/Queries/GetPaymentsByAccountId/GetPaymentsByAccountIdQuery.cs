namespace AbanPay.Application.Payment.Queries.GetPaymentsByAccountId;

public class GetPaymentsByAccountIdQuery : IRequest<PaginatedList<PanelPayment>>
{
    public required int AccountId { get; init; }
    public required int PageNumber { get; init; } = 1;
    public required int PageSize { get; init; } = 15;
}
