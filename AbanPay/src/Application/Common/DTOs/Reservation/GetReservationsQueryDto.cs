using System.Text.Json.Serialization;
using AbanPay.Application.Common.DTOs.Base;

namespace AbanPay.Application.Common.DTOs.Reservation;

public class GetReservationsQueryDto : ReservationBaseDto
{
    [JsonPropertyOrder(1)]
    public AccountBaseDto? Account { get; set; }
}
