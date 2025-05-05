using System.Text.Json.Serialization;
using AbanPay.Application.DTOs.Base;

namespace AbanPay.Application.DTOs.Account;

public class AccountIncludeProfileDto : AccountBaseDto
{
    [JsonPropertyOrder(1)]
    public ProfileBaseDto? PanelProfile { get; set; }

    [JsonPropertyOrder(2)]
    public TelegramUserBaseDto? PanelTelegramuser { get; set; }
}
