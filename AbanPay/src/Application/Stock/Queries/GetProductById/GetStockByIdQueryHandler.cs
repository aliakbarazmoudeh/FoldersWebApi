namespace AbanPay.Application.Product.Queries.GetProductById;

public class GetStockByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetStockByIdQuery, Result<PanelStock>>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));

    public async Task<Result<PanelStock>> Handle(GetStockByIdQuery request, CancellationToken cancellationToken)
    {
        PanelStock? stock = await _context.PanelStocks
            .FirstOrDefaultAsync(x=>x.Id == request.StockId,cancellationToken);
        
        if (stock is null)
            return Result<PanelStock>.Failure(["No Product found with this ID"],ResultErrorType.NotFound);

        return Result<PanelStock>.Success(stock);
    }
}
