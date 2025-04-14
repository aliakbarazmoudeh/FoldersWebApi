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
        List<PanelWallet> walletsContext = await _context.PanelWallets
            .Include(wallet => wallet.Stock)
            .Include(wallet => wallet.Account)
            .OrderBy(wallet => wallet.Account.Id)
            .ToListAsync();

        List<WalletBaseDto> wallets = _mapper.Map<List<WalletBaseDto>>(walletsContext);
        
        var inventoriesWallets =
            wallets.Where(wallet => wallet.Account.Code != 0 && wallet.Account.Code != null).ToList();
        
        var usersWallets = wallets.Where(wallet => wallet.Account.Code == null).ToList();
        
        var debitUserWallets = usersWallets.Where(wallet => wallet.Balance < 0).ToList();
        
        var creditUserWallets = usersWallets.Where(wallet => wallet.Balance > 0).ToList();
        
        IDictionary<string, decimal> inventoriesWalletsOverall = new Dictionary<string, decimal>();
        IDictionary<string, decimal> debitWalletsOverall = new Dictionary<string, decimal>();
        IDictionary<string, decimal> creditWalletsOverall = new Dictionary<string, decimal>();
        
        IDictionary<string, decimal> overall = new Dictionary<string, decimal>();
        
        foreach (WalletBaseDto wallet in inventoriesWallets)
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
        
        foreach (WalletBaseDto wallet in creditUserWallets)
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
        
        foreach (WalletBaseDto wallet in debitUserWallets)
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
        
        
        
        
        return Ok(new
        {
            inventories = inventoriesWallets,
            debitUser = debitUserWallets,
            creditUser = creditUserWallets,
            inventoriesWalletsOverall,
            debitWalletsOverall,
            creditWalletsOverall,
            overall
        });
    }
}
