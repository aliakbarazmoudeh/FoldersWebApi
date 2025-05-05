using AbanPay.Application.DTOs.Account;

namespace AbanPay.Application.DTOs.Overview;

public record GetOverviewDto(
    List<AccountsOverviewDto> Inventories,
    List<AccountsOverviewDto>DebitUser,
    List<AccountsOverviewDto>CreditUser,
    IDictionary<string, decimal> InventoriesWalletsOverall,
    IDictionary<string,decimal> DebitUserWalletsOverall,
    IDictionary<string,decimal> CreditUserWalletsOverall,
    IDictionary<string,decimal> Overall);


