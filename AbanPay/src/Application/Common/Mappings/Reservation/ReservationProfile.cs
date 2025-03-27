using AbanPay.Application.Common.DTOs.Base;
using AbanPay.Application.Common.DTOs.Reservation;

namespace AbanPay.Application.Common.Mappings.Reservation;

public class ReservationProfile : Profile
{
    public ReservationProfile()
    {
        CreateMap<PanelAccount, AccountBaseDto>();
        CreateMap<PanelReservation, GetReservationsQueryDto>();
    }
}
