using AbanPay.Application.Common.DTOs.Order;

namespace AbanPay.Application.Order.Queries.GetOrders;

public class GetOrdersQueryHandler(IApplicationDbContext context, IMapper mapper)
    : IRequestHandler<GetOrdersQuery, PaginatedList<GetOrdersDto>>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));
    private readonly IMapper _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));

    public async Task<PaginatedList<GetOrdersDto>> Handle(GetOrdersQuery request,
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


        List<GetOrdersDto> ordersDto = _mapper.Map<List<GetOrdersDto>>(orders);


        return new PaginatedList<GetOrdersDto>(ordersDto, ordersTotalNumber, request.PageNumber,
            request.PageSize);
    }
}
