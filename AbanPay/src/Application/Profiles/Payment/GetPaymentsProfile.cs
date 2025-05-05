using AbanPay.Application.DTOs.Account;
using AbanPay.Application.DTOs.Base;
using AbanPay.Application.DTOs.Payment;

namespace AbanPay.Application.Profiles.Payment;

public class GetPaymentsProfile : Profile
{
    public GetPaymentsProfile()
    {
        CreateMap<PanelProfile, ProfileBaseDto>();
        CreateMap<PanelTelegramuser, TelegramUserBaseDto>();
        CreateMap<PanelAccount, AccountIncludeProfileDto>();

        CreateMap<PanelPayment, GetPaymentsQueryDto>()
            .ForMember(dest => dest.FullName,
                opt => opt.MapFrom(src =>
                    src.Account!.PanelProfile != null
                        ? src.Account.PanelProfile!.ProfileName
                        : src.Account.PanelTelegramuser!.Fullname));
        
    }

}
