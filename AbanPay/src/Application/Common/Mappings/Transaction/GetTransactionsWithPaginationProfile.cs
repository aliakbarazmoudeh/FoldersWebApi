using AbanPay.Application.Common.DTOs;
using AbanPay.Application.Order.Queries.GetOrdersByAccountIdWithPagination;

namespace AbanPay.Application.Common.Mappings.Transaction;

public class GetTransactionsWithPaginationProfile : Profile
{
    public GetTransactionsWithPaginationProfile()
    {
        CreateMap<PanelProduct, ProductDto>();
        CreateMap<PanelAccount, AccountDto>();
        CreateMap<PanelTransaction, GetTransactionsWithPaginationDto>()
            .ForMember(dest => dest.FullName,
            opt => opt.MapFrom(src =>
                src.Account!.PanelProfile != null
                    ? src.Account.PanelProfile!.ProfileName
                    : src.Account.PanelTelegramuser!.Fullname));
    }
}
