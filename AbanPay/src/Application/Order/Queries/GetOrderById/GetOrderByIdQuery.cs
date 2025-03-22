namespace AbanPay.Application.Order.Queries.GetOrderById;

public record GetOrderByIdQuery : IRequest<Result<PanelOrder>>
{
    public required int OrderId { get; set; }
}
