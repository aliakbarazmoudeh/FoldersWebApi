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
        CreateMap<PanelAccount, AccountBaseDto>();

        CreateMap<PanelPayment, GetPaymentsQueryDto>();

    }

}
