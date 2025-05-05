using AbanPay.Application.Reservation.Commands.CreateReservation;

namespace AbanPay.Application.Profiles.Reservation;

public class CreateReservationCommandProfile : Profile
{
    public CreateReservationCommandProfile()
    {
        CreateMap<CreateReservationCommand, PanelReservation>();
    }
}
