using AbanPay.Application.Common.DTOs.Account;

namespace AbanPay.Application.Common.Mappings.Account;

public class AccountIncludeProfileDtoProfile : Profile
{
    public AccountIncludeProfileDtoProfile()
    {
        CreateMap<PanelProfile, ProfileBaseDto>();
        CreateMap<TelegramUserBaseDto, PanelTelegramuser>();
        CreateMap<PanelAccount, AccountIncludeProfileDto>();
    }
}
