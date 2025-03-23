namespace AbanPay.Application.Product.Commands.CreateProduct;

public class CreateProductCommandHandler(IApplicationDbContext context,IMapper mapper) : IRequestHandler<CreateProductCommand, Result>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));
    private readonly IMapper _mapper = mapper ?? throw new ArgumentException(nameof(mapper));

    public async Task<Result> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        PanelProduct newProduct = _mapper.Map<CreateProductCommand, PanelProduct>(request);
        
        try
        {
            await _context.PanelProducts.AddAsync(newProduct,cancellationToken: cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception e)
        {
            return Result.Failure([e.Message],ResultErrorType.InternalServer);
        }
    }
}
