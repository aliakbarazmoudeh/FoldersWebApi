using AbanPay.Application.Common.DTOs;

namespace AbanPay.Application.Common.Mappings.Reservation;

public class GetReservationsProfile : Profile
{
    public GetReservationsProfile()
    {
        
        
        CreateMap<PanelReservation, ReservationDto>()
            .ForMember(dest => dest.FullName,
                opt => opt.MapFrom(src =>
                    src.Account!.PanelProfile != null
                        ? src.Account.PanelProfile!.ProfileName
                        : src.Account.PanelTelegramuser!.Fullname));
    }
}
