using System.Text.Json.Serialization;
using AbanPay.Application.DTOs.Base;

namespace AbanPay.Application.DTOs.Reservation;

public class GetReservationsQueryDto : ReservationBaseDto
{
    [JsonPropertyOrder(1)]
    public AccountBaseDto? Account { get; set; }
}
