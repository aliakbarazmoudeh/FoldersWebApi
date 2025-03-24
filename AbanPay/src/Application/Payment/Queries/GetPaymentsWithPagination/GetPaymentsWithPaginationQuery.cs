using AbanPay.Application.Common.DTOs;

namespace AbanPay.Application.Payment.Queries.GetPaymentsWithPagination;

public class GetPaymentsWithPaginationQuery : IRequest<PaginatedList<PaymentDto>>
{
    public required int PageNumber { get; init; } = 1;

    public required int PageSize { get; init; } = 15;
}
