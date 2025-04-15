using System.Collections;
using System.Text.Json.Serialization;
using AbanPay.Application.Common.DTOs.Base;
using AbanPay.Application.Common.Mappings.Overview;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace AbanPay.Web.Controllers;

[Route("api/overview")]
[ApiController]
public class OverviewController(IMediator mediator, IApplicationDbContext context, IMapper mapper) : ControllerBase
{
    private readonly IMediator _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));
    private readonly IMapper _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));

    [HttpGet]
    public async Task<IActionResult> GetOverview()
    {
        List<PanelAccount> accountsWithWalletsContext = await _context.PanelAccounts
            .Include(account => account.PanelWallets).ThenInclude(wallet => wallet.Stock)
            .ToListAsync();

        List<GetOverviewDto> accountWithWallets = _mapper.Map<List<GetOverviewDto>>(accountsWithWalletsContext);
        
        var inventoriesWithWallets =
            accountWithWallets.Where(account=>account.Code != 0 && account.Code != null).ToList();

        var usersWallets = accountWithWallets.Where(account => account.Code == null).ToList();

        
        List<GetOverviewDto> debitUsersWallets = usersWallets
            .Select(account => new GetOverviewDto
            {
                Id = account.Id,
                Code = account.Code,
                Ban = account.Ban,
                Rank = account.Rank,
                CreatedAt = account.CreatedAt,
                UpdatedAt = account.UpdatedAt,
                Wallets = account.Wallets.Where(wallet => wallet.Balance < 0).ToList()
            })
            .Where(account => account.Wallets.Any()) // Only include accounts with debit wallets
            .ToList();
        
        List<GetOverviewDto> creditUsersWallets = usersWallets
            .Select(account => new GetOverviewDto
            {
                Id = account.Id,
                Code = account.Code,
                Ban = account.Ban,
                Rank = account.Rank,
                CreatedAt = account.CreatedAt,
                UpdatedAt = account.UpdatedAt,
                Wallets = account.Wallets.Where(wallet => wallet.Balance > 0).ToList()
            })
            .Where(account => account.Wallets.Any()) // Only include accounts with credit wallets
            .ToList();

        IDictionary<string, decimal> inventoriesWalletsOverall = new Dictionary<string, decimal>();
        IDictionary<string, decimal> debitWalletsOverall = new Dictionary<string, decimal>();
        IDictionary<string, decimal> creditWalletsOverall = new Dictionary<string, decimal>();

        IDictionary<string, decimal> overall = new Dictionary<string, decimal>();
        
        foreach (GetOverviewDto account in inventoriesWithWallets)
        {
            foreach (WalletBaseDto wallet in account.Wallets)
            {
                if (!inventoriesWalletsOverall.ContainsKey(wallet.Stock.Iso))
                    inventoriesWalletsOverall.Add(wallet.Stock.Iso, wallet.Balance);
                else
                    inventoriesWalletsOverall[wallet.Stock.Iso] += wallet.Balance;
            
                if (!overall.ContainsKey(wallet.Stock.Iso))
                    overall.Add(wallet.Stock.Iso, wallet.Balance);
                else
                    overall[wallet.Stock.Iso] += wallet.Balance;
            }
        }
        
        foreach (GetOverviewDto account in creditUsersWallets)
        {
            foreach (WalletBaseDto wallet in account.Wallets)
            {
                if (!creditWalletsOverall.ContainsKey(wallet.Stock.Iso))
                    creditWalletsOverall.Add(wallet.Stock.Iso, wallet.Balance);
                else
                    creditWalletsOverall[wallet.Stock.Iso] += wallet.Balance;
        
                if (!overall.ContainsKey(wallet.Stock.Iso))
                    overall.Add(wallet.Stock.Iso, wallet.Balance);
                else
                    overall[wallet.Stock.Iso] += wallet.Balance;
            }
        }
        
        foreach (GetOverviewDto account in debitUsersWallets)
        {
            foreach (WalletBaseDto wallet in account.Wallets)
            {
                if (!debitWalletsOverall.ContainsKey(wallet.Stock.Iso))
                    debitWalletsOverall.Add(wallet.Stock.Iso, wallet.Balance);
                else
                    debitWalletsOverall[wallet.Stock.Iso] += wallet.Balance;
        
                if (!overall.ContainsKey(wallet.Stock.Iso))
                    overall.Add(wallet.Stock.Iso, wallet.Balance);
                else
                    overall[wallet.Stock.Iso] -= wallet.Balance;
            }
        }




        return Ok(new
        {
            inventories = inventoriesWithWallets,
            debitUser = debitUsersWallets,
            creditUser = creditUsersWallets,
            inventoriesWalletsOverall,
            debitWalletsOverall,
            creditWalletsOverall,
            overall
        });
    }
}
