namespace AbanPay.Application.Product.Commands.CreateStock;

public class CreateStockCommandHandler(IApplicationDbContext context,IMapper mapper) : IRequestHandler<CreateStockCommand, Result>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));
    private readonly IMapper _mapper = mapper ?? throw new ArgumentException(nameof(mapper));

    public async Task<Result> Handle(CreateStockCommand request, CancellationToken cancellationToken)
    {
        PanelStock newProduct = _mapper.Map<CreateStockCommand, PanelStock>(request);
        
        try
        {
            await _context.PanelStocks.AddAsync(newProduct,cancellationToken: cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception e)
        {
            return Result.Failure([e.Message],ResultErrorType.InternalServer);
        }
    }
}
