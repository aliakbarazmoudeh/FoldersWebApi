using AbanPay.Application.DTOs.Base;
using AbanPay.Application.DTOs.Reservation;

namespace AbanPay.Application.Profiles.Reservation;

public class ReservationProfile : Profile
{
    public ReservationProfile()
    {
        CreateMap<PanelAccount, AccountBaseDto>();
        CreateMap<PanelReservation, GetReservationsQueryDto>();
    }
}
