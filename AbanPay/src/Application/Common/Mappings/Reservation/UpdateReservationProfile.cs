using AbanPay.Application.Common.DTOs.Base;
using Microsoft.AspNetCore.SignalR;

namespace AbanPay.Application.Common.Mappings.Reservation;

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
