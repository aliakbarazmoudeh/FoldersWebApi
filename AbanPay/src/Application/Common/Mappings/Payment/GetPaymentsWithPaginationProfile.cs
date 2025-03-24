using AbanPay.Application.Common.DTOs;

namespace AbanPay.Application.Common.Mappings.Payment;

public class GetPaymentsWithPaginationProfile : Profile
{
    public GetPaymentsWithPaginationProfile()
    {
        CreateMap<PanelProfile, ProfileDto>();
        CreateMap<PanelTelegramuser, TelegramUserDto>();
        CreateMap<PanelAccount, AccountDto>();

        CreateMap<PanelPayment, PaymentDto>()
            .ForMember(dest => dest.FullName,
                opt => opt.MapFrom(src =>
                    src.Account!.PanelProfile != null
                        ? src.Account.PanelProfile!.ProfileName
                        : src.Account.PanelTelegramuser!.Fullname));
        
    }

}
