using AbanPay.Application.DTOs.Base;

namespace AbanPay.Application.Profiles.Account;

public class TelegramProfileMappingProfile : Profile
{
    public TelegramProfileMappingProfile()
    {
        CreateMap<TelegramUserBaseDto, PanelTelegramuser>();
    }
}
