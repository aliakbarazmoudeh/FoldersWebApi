using AbanPay.Application.Common.DTOs;
using AbanPay.Application.Common.DTOs.Base;
using AbanPay.Application.Common.DTOs.Reservation;

namespace AbanPay.Application.Common.Mappings.Reservation;

public class GetReservationsProfile : Profile
{
    public GetReservationsProfile()
    {
        CreateMap<PanelAccount, AccountBaseDto>();
        CreateMap<PanelReservation, GetReservationsQueryDto>();
    }
}
