namespace AbanPay.Application.Common.Mappings.Payment;

public class GetPaymentsProfile : Profile
{
    public GetPaymentsProfile()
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
