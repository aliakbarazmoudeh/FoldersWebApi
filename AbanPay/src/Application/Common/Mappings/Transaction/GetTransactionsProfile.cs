namespace AbanPay.Application.Common.Mappings.Transaction;

public class GetTransactionsProfile : Profile
{
    public GetTransactionsProfile()
    {
        CreateMap<PanelProduct, ProductDto>();
        CreateMap<PanelAccount, AccountDto>();
        CreateMap<PanelTransaction, GetTransactionsDto>()
            .ForMember(dest => dest.FullName,
            opt => opt.MapFrom(src =>
                src.Account!.PanelProfile != null
                    ? src.Account.PanelProfile!.ProfileName
                    : src.Account.PanelTelegramuser!.Fullname));
    }
}
