using AbanPay.Application.DTOs.Base;
using AbanPay.Application.DTOs.Reservation;

namespace AbanPay.Application.Profiles.Reservation;

public class GetReservationsProfile : Profile
{
    public GetReservationsProfile()
    {
        CreateMap<PanelAccount, AccountBaseDto>();
        CreateMap<PanelReservation, GetReservationsQueryDto>();
    }
}
