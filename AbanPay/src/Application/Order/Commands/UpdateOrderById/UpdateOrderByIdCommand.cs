using AbanPay.Application.DTOs.Base;

namespace AbanPay.Application.Order.Commands.UpdateOrderById;

public class UpdateOrderByIdCommand : IRequest<Result>
{
    public required int OrderId { get; init; }
    public required OrderBaseDto NewOrder { get; init; }
}
