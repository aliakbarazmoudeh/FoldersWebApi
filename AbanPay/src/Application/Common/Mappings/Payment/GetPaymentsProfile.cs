using AbanPay.Application.Common.DTOs.Base;
using AbanPay.Application.Common.DTOs.Payment;

namespace AbanPay.Application.Common.Mappings.Payment;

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
