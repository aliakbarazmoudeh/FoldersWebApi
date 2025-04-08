using AbanPay.Application.Common.DTOs.Account;
using AbanPay.Application.Common.DTOs.Base;

namespace AbanPay.Application.Account.Queries.GetAccountById;

public class GetAccountByIdQueryHandler(IApplicationDbContext context,IMapper mapper)
    : IRequestHandler<GetAccountByIdQuery, Result<AccountIncludeProfileDto>>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));
    private readonly IMapper _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));

    public async Task<Result<AccountIncludeProfileDto>> Handle(GetAccountByIdQuery request, CancellationToken cancellationToken)
    {
        PanelAccount? account = await _context.PanelAccounts
            .Include(account=>account.PanelProfile)
            .Include(account=>account.PanelTelegramuser)
            .FirstOrDefaultAsync(x => x.Id == request.AccountId, cancellationToken);
        
        if (account is null) return Result<AccountIncludeProfileDto>.Failure(["no account found with this id"],ResultErrorType.NotFound);
        
        AccountIncludeProfileDto mappedAccountIncludeProfileDto = _mapper.Map<AccountIncludeProfileDto>(account);
        
        return Result<AccountIncludeProfileDto>.Success(mappedAccountIncludeProfileDto);
    }
}
