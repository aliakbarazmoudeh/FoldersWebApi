using AbanPay.Application.Profiles;

namespace AbanPay.Application.Bank.Queries.GetBanks;

public class GetBanksQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetBanksQuery, PaginatedList<PanelBank>>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));

    public async Task<PaginatedList<PanelBank>> Handle(GetBanksQuery request,
        CancellationToken cancellationToken)
    {
        return await _context.PanelBanks
            .OrderByDescending(b => b.Id)
            .PaginatedListAsync(request.PageNumber, request.PageSize);
    }
}
