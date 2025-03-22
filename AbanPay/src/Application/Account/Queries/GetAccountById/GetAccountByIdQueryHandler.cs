using AbanPay.Application.Common.Enums;

namespace AbanPay.Application.Account.Queries.GetAccountById;

public class GetAccountByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAccountByIdQuery, Result<PanelAccount>>
{
    private readonly IApplicationDbContext _context = context;

    public async Task<Result<PanelAccount>> Handle(GetAccountByIdQuery request, CancellationToken cancellationToken)
    {
        PanelAccount? account = await _context.PanelAccounts.FirstOrDefaultAsync(x => x.Id == request.AccountId, cancellationToken);
        
        if (account is null) return Result<PanelAccount>.Failure(["no account found with this id"],ResultErrorType.NotFound);
        
        return Result<PanelAccount>.Success(account);
    }
}
