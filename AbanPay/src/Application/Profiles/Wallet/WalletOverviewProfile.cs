using AbanPay.Application.DTOs.Wallet;

namespace AbanPay.Application.Profiles.Wallet;

public class WalletOverviewProfile : Profile
{
    public WalletOverviewProfile()
    {
        CreateMap<PanelWallet, WalletOverviewDto>()
            .ForMember(dest=>dest.Balance, 
                opt=>opt.MapFrom(src=>-src.Balance));
    }
}
