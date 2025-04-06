namespace AbanPay.Application.Product.Commands.UpdateProductById;

public class UpdateStockByIdCommandHandler(IApplicationDbContext context, IMapper mapper)
    : IRequestHandler<UpdateStockByIdCommand, Result>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));
    private readonly IMapper _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));

    public async Task<Result> Handle(UpdateStockByIdCommand request, CancellationToken cancellationToken)
    {
        PanelStock? stock =
            await _context.PanelStocks.FirstOrDefaultAsync(x => x.Id == request.ProductId, cancellationToken);
        
        if (stock is null)
            return Result.Failure(["No Product found with this id"], ResultErrorType.NotFound);
        
        stock = _mapper.Map<PanelStock>(request);
        
        try
        {
            _context.PanelStocks.Update(stock);
            await _context.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception e)
        {
            return Result.Failure([e.Message], ResultErrorType.InternalServer);
        }
    }
}
