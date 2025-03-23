namespace AbanPay.Application.Product.Commands.UpdateProductById;

public class UpdateProductByIdCommandHandler(IApplicationDbContext context, IMapper mapper)
    : IRequestHandler<UpdateProductByIdCommand, Result>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));
    private readonly IMapper _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));

    public async Task<Result> Handle(UpdateProductByIdCommand request, CancellationToken cancellationToken)
    {
        PanelProduct? product =
            await _context.PanelProducts.FirstOrDefaultAsync(x => x.Id == request.ProductId, cancellationToken);

        if (product is null)
            return Result.Failure(["No Product found with this id"], ResultErrorType.NotFound);

        product = _mapper.Map<PanelProduct>(request);

        try
        {
            _context.PanelProducts.Update(product);
            await _context.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception e)
        {
            return Result.Failure([e.Message], ResultErrorType.InternalServer);
        }
    }
}
