using System.Collections;
using AbanPay.Application.DTOs.Account;
using AbanPay.Application.DTOs.Stock;
using AbanPay.Application.DTOs.Wallet;

namespace AbanPay.Application.Profiles.Overview;

public class WalletBaseProfile : Profile
{
    public WalletBaseProfile()
    {
        
        CreateMap<PanelAccount, AccountsOverviewDto>()
            .ForMember(dest => dest.Wallets, 
                opt => opt.MapFrom(src => src.PanelWallets.Any() == true 
                    ? (IEnumerable)src.PanelWallets 
                    : new List<WalletOverviewDto> { 
                        new WalletOverviewDto
                        { 
                            Id = 0, 
                            Balance = 0, 
                            Stock = new StockOverviewDto
                            { 
                                Iso = "irr" 
                            } 
                        } 
                    }));
    }
}
