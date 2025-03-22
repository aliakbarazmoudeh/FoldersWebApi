namespace AbanPay.Application.Order.Queries.GetOrdersByAccountIdWithPagination;

public class GetOrdersByAccountIdWithPaginationQueryHandler(
    IApplicationDbContext context,
    IMapper mapper)
    : IRequestHandler<GetOrdersByAccountIdWithPaginationQuery, PaginatedList<GetOrdersByAccountIdWithPaginationDto>>
{
    private readonly IApplicationDbContext _context = context;
    private readonly IMapper _mapper = mapper;

    public async Task<PaginatedList<GetOrdersByAccountIdWithPaginationDto>> Handle(
        GetOrdersByAccountIdWithPaginationQuery request,
        CancellationToken cancellationToken)
    {
        int totalOrdersCount = await _context.PanelOrders.CountAsync(cancellationToken: cancellationToken);

        List<PanelOrder> orders = await _context.PanelOrders
            .Include(x => x.Account!.PanelProfile)
            .Include(x => x.Product)
            .Include(x => x.Account!.PanelTelegramuser)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken: cancellationToken);


        // Map Over Model To DTO
        List<GetOrdersByAccountIdWithPaginationDto> res =
            _mapper.Map<List<GetOrdersByAccountIdWithPaginationDto>>(orders);

        // Make Pagination
        PaginatedList<GetOrdersByAccountIdWithPaginationDto> paginatedOrders =
            new PaginatedList<GetOrdersByAccountIdWithPaginationDto>(res, totalOrdersCount, request.PageNumber,
                request.PageSize);


        return paginatedOrders;
    }
}
