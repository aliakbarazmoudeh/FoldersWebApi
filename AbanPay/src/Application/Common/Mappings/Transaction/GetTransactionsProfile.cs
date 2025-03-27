using AbanPay.Application.Common.DTOs.Account;
using AbanPay.Application.Common.DTOs.Base;
using AbanPay.Application.Common.DTOs.Product;
using AbanPay.Application.Common.DTOs.Transaction;

namespace AbanPay.Application.Common.Mappings.Transaction;

public class GetTransactionsProfile : Profile
{
    public GetTransactionsProfile()
    {
        CreateMap<PanelProduct, ProductBaseDto>();
        CreateMap<PanelAccount, AccountIncludeProfileDto>();
        CreateMap<PanelTransaction, GetTransactionsQueryDto>()
            .ForMember(dest => dest.FullName,
            opt => opt.MapFrom(src =>
                src.Account!.PanelProfile != null
                    ? src.Account.PanelProfile!.ProfileName
                    : src.Account.PanelTelegramuser!.Fullname));
    }
}
