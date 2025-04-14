using System.Text.Json.Serialization;
using AbanPay.Application.Common.DTOs.Base;

namespace AbanPay.Application.Common.Mappings.Overview;

public class GetOverviewDto : AccountBaseDto
{
    
    [JsonPropertyOrder(1)]
    public ICollection<WalletBaseDto>? PanelWallets { get; set; }
}

public class WalletBaseProfile : Profile
{
    public WalletBaseProfile()
    {
        CreateMap<PanelAccount, GetOverviewDto>();
        CreateMap<PanelWallet, WalletBaseDto>().ForMember(dest=>dest.Balance, opt=>opt.MapFrom(src=>src.Balance * (-1)));
        CreateMap<PanelStock, StockBaseDto>();
        
        
    }
}
