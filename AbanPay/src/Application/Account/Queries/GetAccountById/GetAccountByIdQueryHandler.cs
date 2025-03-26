namespace AbanPay.Application.Account.Queries.GetAccountById;

public class GetAccountByIdQueryHandler(IApplicationDbContext context,IMapper mapper)
    : IRequestHandler<GetAccountByIdQuery, Result<AccountDto>>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));
    private readonly IMapper _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));

    public async Task<Result<AccountDto>> Handle(GetAccountByIdQuery request, CancellationToken cancellationToken)
    {
        PanelAccount? account = await _context.PanelAccounts.FirstOrDefaultAsync(x => x.Id == request.AccountId, cancellationToken);
        
        if (account is null) return Result<AccountDto>.Failure(["no account found with this id"],ResultErrorType.NotFound);
        
        AccountDto mappedAccountDto = _mapper.Map<AccountDto>(account);
        
        return Result<AccountDto>.Success(mappedAccountDto);
    }
}
