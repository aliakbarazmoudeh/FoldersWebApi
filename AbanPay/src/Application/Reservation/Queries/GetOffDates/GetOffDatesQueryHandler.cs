namespace AbanPay.Application.Reservation.Queries.GetOffDates;

public class GetOffDatesQueryHandler(IReservationRepository reservationRepository)
    : IRequestHandler<GetOffDatesQuery, List<PanelOffdate>>
{
    private readonly IReservationRepository _reservationRepository =
        reservationRepository ?? throw new ArgumentNullException(nameof(reservationRepository));

    public Task<List<PanelOffdate>> Handle(GetOffDatesQuery request, CancellationToken cancellationToken)
    {
        return _reservationRepository.GetOffDatesAsync(cancellationToken);
    }
}
