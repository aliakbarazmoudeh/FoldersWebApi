using AbanPay.Application.DTOs.Account;

namespace AbanPay.Application.Profiles.Account;

public class AccountMappingProfile : Profile
{
    public AccountMappingProfile()
    {
        CreateMap<PanelAccount, AccountIncludeProfileDto>();
    }
}
