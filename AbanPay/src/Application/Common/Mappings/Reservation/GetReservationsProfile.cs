using AbanPay.Application.Common.DTOs;
using AbanPay.Application.Common.DTOs.Reservation;

namespace AbanPay.Application.Common.Mappings.Reservation;

public class GetReservationsProfile : Profile
{
    public GetReservationsProfile()
    {
        
        
        CreateMap<PanelReservation, GetReservationsQueryDto>()
            .ForMember(dest => dest.FullName,
                opt => opt.MapFrom(src =>
                    src.Account!.PanelProfile != null
                        ? src.Account.PanelProfile!.ProfileName
                        : src.Account.PanelTelegramuser!.Fullname));
    }
}
