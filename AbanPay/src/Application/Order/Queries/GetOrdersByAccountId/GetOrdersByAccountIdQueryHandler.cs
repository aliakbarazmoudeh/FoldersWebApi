using AbanPay.Application.Profiles;

namespace AbanPay.Application.Order.Queries.GetOrdersByAccountId;

public class GetOrdersByAccountIdQueryHandler(
    IApplicationDbContext context)
    : IRequestHandler<GetOrdersByAccountIdQuery, Result<PaginatedList<PanelOrder>>>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));

    public async Task<Result<PaginatedList<PanelOrder>>> Handle(
        GetOrdersByAccountIdQuery request,
        CancellationToken cancellationToken)
    {
        PaginatedList<PanelOrder> orders = await _context.PanelOrders
            .Where(p => p.AccountId == request.AccountId)
            .Include(p => p.Stock)
            .OrderByDescending(p => p.CreatedAt)
            .PaginatedListAsync(request.PageNumber,request.PageSize);

        return Result<PaginatedList<PanelOrder>>.Success(orders);
    }
}
