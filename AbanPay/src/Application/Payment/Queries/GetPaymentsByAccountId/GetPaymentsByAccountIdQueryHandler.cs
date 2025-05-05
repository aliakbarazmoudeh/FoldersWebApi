using AbanPay.Application.Profiles;

namespace AbanPay.Application.Payment.Queries.GetPaymentsByAccountId;

public class GetPaymentsByAccountIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetPaymentsByAccountIdQuery, PaginatedList<PanelPayment>>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));

    public async Task<PaginatedList<PanelPayment>> Handle(GetPaymentsByAccountIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _context.PanelPayments
            .OrderByDescending(payment=>payment.CreatedAt)
            .Where(p => p.AccountId == request.AccountId)
            .PaginatedListAsync(request.PageNumber, request.PageSize);
    }
}
