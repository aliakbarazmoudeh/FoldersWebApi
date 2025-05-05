using System.Linq.Expressions;
using AbanPay.Application.DTOs.Order;

namespace AbanPay.Application.Order.Queries.GetOrders;

public class GetOrdersQueryHandler(IMapper mapper, IGenericRepository<PanelOrder> repository)
    : IRequestHandler<GetOrdersQuery, PaginatedList<GetOrdersDto>>
{
    private readonly IMapper _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));

    private readonly IGenericRepository<PanelOrder> _orderRepository =
        repository ?? throw new ArgumentNullException(nameof(repository));

    public async Task<PaginatedList<GetOrdersDto>> Handle(GetOrdersQuery request,
        CancellationToken cancellationToken)
    {
        int ordersTotalNumber = await _orderRepository.CountAsync(cancellationToken);

        IReadOnlyList<PanelOrder> orders = await _orderRepository.GetPaginatedAsync(
            pageNumber: request.PageNumber,
            pageSize: request.PageSize,
            orderBy: query => query.OrderByDescending(order => order.CreatedAt),
            includes: query => query
                .Include(order=>order.Stock)
                .Include(order => order.Account)
                .ThenInclude(account =>account!.PanelProfile)
                .Include(order => order.Account)
                .ThenInclude(account => account.PanelTelegramuser),
            cancellationToken: cancellationToken);

        List<GetOrdersDto> ordersDto = _mapper.Map<List<GetOrdersDto>>(orders);

        return new PaginatedList<GetOrdersDto>(
            items: ordersDto,
            count: ordersTotalNumber,
            pageNumber: request.PageNumber,
            pageSize: request.PageSize
            );
    }
}
