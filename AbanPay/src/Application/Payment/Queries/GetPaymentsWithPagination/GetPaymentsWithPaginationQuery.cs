namespace AbanPay.Application.Payment.Queries.GetPaymentsWithPagination;

public class GetPaymentsWithPaginationQuery : IRequest<PaginatedList<PanelPayment>>
{
    public required int PageNumber { get; init; } = 1;

    public required int PageSize { get; init; } = 15;
}
