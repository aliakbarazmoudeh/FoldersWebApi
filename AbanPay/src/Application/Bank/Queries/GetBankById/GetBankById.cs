using AbanPay.Application.Common.Interfaces;
using AbanPay.Domain.Entities;

namespace AbanPay.Application.Bank.Queries.GetBankById;

public record GetBankByIdQuery : IRequest<PanelBank?>
{
    public int? BankId { get; set; }
}

public class GetBankByIdQueryHandler(IApplicationDbContext context) : IRequestHandler<GetBankByIdQuery, PanelBank?>
{
    private readonly IApplicationDbContext _context = context;

    public async Task<PanelBank?> Handle(GetBankByIdQuery request, CancellationToken cancellationToken)
    {
        return 
            await _context
            .PanelBanks
            .FirstOrDefaultAsync(x => x.Id == request.BankId, cancellationToken);
    }
}
