namespace AbanPay.Application.Order.Queries.GetOrdersByAccountIdWithPagination;

public class GetOrdersByAccountIdWithPaginationQueryHandler(
    IApplicationDbContext context)
    : IRequestHandler<GetOrdersByAccountIdWithPaginationQuery, Result<PaginatedList<PanelOrder>>>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));

    public async Task<Result<PaginatedList<PanelOrder>>> Handle(
        GetOrdersByAccountIdWithPaginationQuery request,
        CancellationToken cancellationToken)
    {
        PaginatedList<PanelOrder> orders = await _context.PanelOrders
            .Where(p => p.AccountId == request.AccountId)
            .OrderByDescending(p => p.CreatedAt)
            .PaginatedListAsync(request.PageNumber,request.PageSize);

        return Result<PaginatedList<PanelOrder>>.Success(orders);
    }
}
