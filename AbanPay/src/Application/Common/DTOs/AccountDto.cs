using AbanPay.Application.Order.Queries.GetOrdersByAccountIdWithPagination;

namespace AbanPay.Application.Common.DTOs;

public class AccountDto
{
    public int Id { get; set; }

    public short? Code { get; set; }

    public short Ban { get; set; }

    public short Rank { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public ProfileDto? PanelProfile { get; set; }

    public TelegramUserDto? PanelTelegramuser { get; set; }

}
