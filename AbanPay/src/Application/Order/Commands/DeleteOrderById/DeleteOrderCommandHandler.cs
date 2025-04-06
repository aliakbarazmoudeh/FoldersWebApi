namespace AbanPay.Application.Order.Commands.DeleteOrderById;

public class DeleteOrderCommandHandler(IApplicationDbContext context) : IRequestHandler<DeleteOrderByIdCommand, Result>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));

    public async Task<Result> Handle(DeleteOrderByIdCommand request, CancellationToken cancellationToken)
    {
        PanelOrder? panelOrder = await _context.PanelOrders
            .FirstOrDefaultAsync(o=>o.Id == request.OrderId, cancellationToken);

        if (panelOrder is null)
            return Result.Failure(["there is no order with this id"], ResultErrorType.NotFound);
        
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            _context.PanelOrders.Remove(panelOrder);
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception e)
        {
            await transaction.RollbackAsync(cancellationToken);
            throw new ApplicationException(e.Message, e);
        }
    }
}
