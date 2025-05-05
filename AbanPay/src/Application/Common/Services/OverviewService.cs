using AbanPay.Application.DTOs.Account;

namespace AbanPay.Application.Common.Services;

public static class OverviewService
{
    public static Dictionary<string, decimal> CalculateWalletBalancesByIso(
        this IEnumerable<AccountsOverviewDto> accountsWithWallets)
    {
        return accountsWithWallets
            .SelectMany(account => account.Wallets)
            .GroupBy(wallet => wallet.Stock.Iso)
            .ToDictionary(
                group => group.Key,
                group => group.Sum(wallet => wallet.Balance)
            );
    }
    
    public static void MergeWithDictionary(
        this Dictionary<string, decimal> target,
        Dictionary<string, decimal> source,
        bool isDebit = false)
    {
        foreach (var (currency, amount) in source)
        {
            var value = isDebit ? -amount : amount;

            if (!target.TryAdd(currency, value))
            {
                target[currency] += value;
            }
        }
    }
}
