using AbanPay.Application.Common.Enums;

namespace AbanPay.Application.Order.Queries.GetOrderById;
public class GetOrderByIdHandler(IApplicationDbContext context) : IRequestHandler<GetOrderByIdQuery, Result<PanelOrder>>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));

    public async Task<Result<PanelOrder>> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        PanelOrder? order = await _context.PanelOrders.FirstOrDefaultAsync(x => x.Id == request.OrderId, cancellationToken);

        if (order is null) 
            return Result<PanelOrder>.Failure(["no order found with this id"], ResultErrorType.NotFound);
        
        return Result<PanelOrder>.Success(order);
    }
}
