using AbanPay.Application.Common.DTOs.Base;

namespace AbanPay.Application.Order.Commands.UpdateOrderById;

public class UpdateOrderByIdCommandHandler(IApplicationDbContext context, IMapper mapper)
    : IRequestHandler<UpdateOrderByIdCommand, Result>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));
    private readonly IMapper _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));

    public async Task<Result> Handle(UpdateOrderByIdCommand request, CancellationToken cancellationToken)
    {
        PanelOrder? order = await _context.PanelOrders
            .FirstOrDefaultAsync(order => order.Id == request.OrderId, cancellationToken);
        
        if (order is null)
            return Result.Failure(["there is no order with this Id"], ResultErrorType.NotFound);
        
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            order = _mapper.Map(request.NewOrder, order);
            _context.PanelOrders.Update(order);
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception)
        {
            await transaction.RollbackAsync(cancellationToken);
            return Result.Failure(["can not commit update order by id"], ResultErrorType.InternalServer);
        }
    }
}
