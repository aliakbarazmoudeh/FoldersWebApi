using AbanPay.Application.DTOs.Account;
using AbanPay.Application.DTOs.Base;

namespace AbanPay.Application.Profiles.Account;

public class AccountProfileMappingProfile : Profile
{
    public AccountProfileMappingProfile()
    {
        CreateMap<PanelProfile, ProfileBaseDto>();
    }
}
