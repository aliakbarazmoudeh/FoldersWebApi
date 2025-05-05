using AbanPay.Application.Common.Services;
using AbanPay.Application.DTOs.Account;
using AbanPay.Application.DTOs.Overview;

namespace AbanPay.Application.Overview.Queries;

public class GetOverviewQueryHandler(IAccountsRepository accountRepository, IMapper mapper)
    : IRequestHandler<GetOverviewQuery, GetOverviewDto>
{
    private readonly IAccountsRepository _accountRepository =
        accountRepository ?? throw new ArgumentNullException(nameof(accountRepository));

    private readonly IMapper _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));

    public async Task<GetOverviewDto> Handle(GetOverviewQuery request, CancellationToken cancellationToken)
    {
        List<AccountsOverviewDto> inventoriesWithWallets =
            _mapper.Map<List<AccountsOverviewDto>>(await _accountRepository.GetInventoriesWithWalletsAsync());

        List<AccountsOverviewDto> debitsWithWallets =
            _mapper.Map<List<AccountsOverviewDto>>(await _accountRepository.GetDebitUsersWithWalletsAsync());

        List<AccountsOverviewDto> creditsWithWallets =
            _mapper.Map<List<AccountsOverviewDto>>(await _accountRepository.GetCreditUsersWithWalletsAsync());

        Dictionary<string, decimal> inventoriesWalletsOverallBalancesByIso =
            inventoriesWithWallets.CalculateWalletBalancesByIso();

        Dictionary<string, decimal> debitWalletsOverallBalancesByIso =
            debitsWithWallets.CalculateWalletBalancesByIso();

        Dictionary<string, decimal> creditWalletsOverallBalancesByIso =
            creditsWithWallets.CalculateWalletBalancesByIso();

        Dictionary<string, decimal> overallBalancesByIso = new();

        overallBalancesByIso.MergeWithDictionary(inventoriesWalletsOverallBalancesByIso);
        overallBalancesByIso.MergeWithDictionary(debitWalletsOverallBalancesByIso, isDebit:true);
        overallBalancesByIso.MergeWithDictionary(creditWalletsOverallBalancesByIso);

        return new GetOverviewDto(
            Inventories: inventoriesWithWallets,
            CreditUser: creditsWithWallets,
            DebitUser: debitsWithWallets,
            InventoriesWalletsOverall: inventoriesWalletsOverallBalancesByIso,
            CreditUserWalletsOverall: creditWalletsOverallBalancesByIso,
            DebitUserWalletsOverall: debitWalletsOverallBalancesByIso,
            Overall: overallBalancesByIso
        );
    }
}
