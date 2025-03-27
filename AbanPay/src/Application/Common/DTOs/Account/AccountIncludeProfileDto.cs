using System.Text.Json.Serialization;
using AbanPay.Application.Common.DTOs.Base;

namespace AbanPay.Application.Common.DTOs.Account;

public class AccountIncludeProfileDto : AccountBaseDto
{
    [JsonPropertyOrder(1)]
    public ProfileBaseDto? PanelProfile { get; set; }

    [JsonPropertyOrder(2)]
    public TelegramUserBaseDto? PanelTelegramuser { get; set; }
}
