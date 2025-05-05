namespace AbanPay.Application.Stock.Queries.GetStockById;

public record GetStockByIdQuery : IRequest<Result<PanelStock>>
{
    public int? StockId { get; init; }
}
