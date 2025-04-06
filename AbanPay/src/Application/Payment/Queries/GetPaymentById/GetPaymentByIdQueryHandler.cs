using AbanPay.Application.Common.Enums;

namespace AbanPay.Application.Payment.Queries.GetPaymentById;

public class GetPaymentByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetPaymentByIdQuery, Result<PanelPayment?>>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));

    public async Task<Result<PanelPayment?>> Handle(GetPaymentByIdQuery request, CancellationToken cancellationToken)
    {
        PanelPayment? payment =
            await _context.PanelPayments.FirstOrDefaultAsync(x => x.Id == request.PaymentId, cancellationToken);

        if (payment is null)
            return Result<PanelPayment?>.Failure(["Payment not found with this id"], ResultErrorType.NotFound);
        
        return Result<PanelPayment?>.Success(payment);
    }
}
