using AbanPay.Application.DTOs.Base;

namespace AbanPay.Application.Profiles.Reservation;

public class UpdateReservationProfile : Profile
{
    public UpdateReservationProfile()
    {
        CreateMap<PanelReservation, ReservationBaseDto>()
            .ForAllMembers(
                opt => 
                    opt.Condition((src, dest, srcMember) => srcMember != null));
    }
}
