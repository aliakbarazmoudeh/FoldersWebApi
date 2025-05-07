namespace AbanPay.Application.Reservation.Queries.GetOffSessionsByDay;

public class GetSessionsByDayQueryHandler(IReservationRepository reservationRepository) : IRequestHandler<GetSessionsByDayQuery, List<PanelOffdate>>
{
    private readonly IReservationRepository _reservationRepository = reservationRepository ?? throw new ArgumentNullException(nameof(reservationRepository));

    public Task<List<PanelOffdate>> Handle(GetSessionsByDayQuery request, CancellationToken cancellationToken)
    {
        return _reservationRepository.GetOffSessionsByDayAsync(request.Date, cancellationToken);
    }
}
