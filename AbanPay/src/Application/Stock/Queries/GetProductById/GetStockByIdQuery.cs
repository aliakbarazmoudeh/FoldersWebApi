namespace AbanPay.Application.Product.Queries.GetProductById;

public record GetStockByIdQuery : IRequest<Result<PanelStock>>
{
    public int? StockId { get; init; }
}
