using AbanPay.Application.Common.DTOs.Payment;

namespace AbanPay.Application.Payment.Queries.GetPayments;

public class GetPaymentsQuery : IRequest<PaginatedList<GetPaymentsQueryDto>>
{
    public required int PageNumber { get; init; } = 1;

    public required int PageSize { get; init; } = 15;
}
