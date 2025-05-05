namespace AbanPay.Application.Order.Commands.DeleteOrderById;

public record DeleteOrderByIdCommand : IRequest<Result>
{
    public required int OrderId { get; init; }
}
