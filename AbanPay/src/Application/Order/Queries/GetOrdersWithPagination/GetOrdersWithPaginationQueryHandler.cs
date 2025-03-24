using AbanPay.Application.Common.DTOs;

namespace AbanPay.Application.Order.Queries.GetOrdersWithPagination;

public class GetOrdersWithPaginationQueryHandler(IApplicationDbContext context, IMapper mapper)
    : IRequestHandler<GetOrdersWithPaginationQuery, PaginatedList<GetOrdersIncludeProductDto>>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));
    private readonly IMapper _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));

    public async Task<PaginatedList<GetOrdersIncludeProductDto>> Handle(GetOrdersWithPaginationQuery request,
        CancellationToken cancellationToken)
    {
        int ordersTotalNumber = await _context.PanelOrders.CountAsync(cancellationToken);

        List<PanelOrder> orders = await _context.PanelOrders
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Include(x => x.Account!.PanelProfile)
            .Include(x => x.Product)
            .Include(x => x.Account!.PanelTelegramuser)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);


        List<GetOrdersIncludeProductDto> ordersDto = _mapper.Map<List<GetOrdersIncludeProductDto>>(orders);


        return new PaginatedList<GetOrdersIncludeProductDto>(ordersDto, ordersTotalNumber, request.PageNumber,
            request.PageSize);
    }
}
