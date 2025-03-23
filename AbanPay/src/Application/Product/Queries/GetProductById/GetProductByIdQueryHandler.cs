using AbanPay.Application.Common.Enums;

namespace AbanPay.Application.Product.Queries.GetProductById;

public class GetProductByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetProductByIdQuery, Result<PanelProduct>>
{
    private readonly IApplicationDbContext _context = context;

    public async Task<Result<PanelProduct>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        PanelProduct? product = await _context.PanelProducts
            .FirstOrDefaultAsync(x=>x.Id == request.ProductId,cancellationToken);
        
        if (product is null)
            return Result<PanelProduct>.Failure(["No Product found with this ID"],ResultErrorType.NotFound);

        return Result<PanelProduct>.Success(product);
    }
}
