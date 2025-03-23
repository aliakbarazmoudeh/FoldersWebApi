namespace AbanPay.Application.Product.Queries.GetProductById;

public record GetProductByIdQuery : IRequest<Result<PanelProduct>>
{
    public int? ProductId { get; init; }
}
