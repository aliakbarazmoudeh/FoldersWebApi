using System.Text.Json.Serialization;
namespace AbanPay.Domain.Enums;

public enum OrderStatus
{
    Pending = 0,
    Failed = 1,
    Completed = 2,
    Cancel = 3
}
