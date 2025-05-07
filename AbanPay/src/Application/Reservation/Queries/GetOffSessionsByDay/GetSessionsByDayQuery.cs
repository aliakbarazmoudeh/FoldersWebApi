namespace AbanPay.Application.Reservation.Queries.GetOffSessionsByDay;

public sealed record GetSessionsByDayQuery(DateOnly Date) : IRequest<List<PanelOffdate>>;
