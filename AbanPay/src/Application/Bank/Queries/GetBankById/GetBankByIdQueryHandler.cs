using AbanPay.Application.Common.Enums;

namespace AbanPay.Application.Bank.Queries.GetBankById;

public class GetBankByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetBankByIdQuery, Result<PanelBank>>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));

    public async Task<Result<PanelBank>> Handle(GetBankByIdQuery request, CancellationToken cancellationToken)
    {
        PanelBank? bank = await _context.PanelBanks.FirstOrDefaultAsync(b => b.Id == request.BankId, cancellationToken);

        if (bank is null)
            return Result<PanelBank>.Failure(["No bank found with this ID"], ResultErrorType.NotFound);

        return Result<PanelBank>.Success(bank);
    }
}
