using System.Text.Json.Serialization;
using AbanPay.Application.Common.DTOs.Base;

namespace AbanPay.Application.Common.Mappings.Overview;

public class GetOverviewDto : AccountBaseDto
{
    
    [JsonPropertyOrder(1)]
    public required ICollection<WalletBaseDto> Wallets { get; init; }
}

public class WalletBaseProfile : Profile
{
    public WalletBaseProfile()
    {
        CreateMap<PanelStock, StockBaseDto>();
        CreateMap<PanelWallet, WalletBaseDto>().ForMember(dest=>dest.Balance, opt=>opt.MapFrom(src=>src.Balance * (-1)));
        CreateMap<PanelAccount, GetOverviewDto>()
            .ForMember(dest=>dest.Wallets, opt=>opt.MapFrom(src=>src.PanelWallets));
    }
}
