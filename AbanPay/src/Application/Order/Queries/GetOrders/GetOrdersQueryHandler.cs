using System.Linq.Expressions;
using AbanPay.Application.Common.DTOs.Order;

namespace AbanPay.Application.Order.Queries.GetOrders;

public class GetOrdersQueryHandler(IMapper mapper, IGenericRepository<PanelOrder> repository)
    : IRequestHandler<GetOrdersQuery, PaginatedList<GetOrdersDto>>
{
    private readonly IMapper _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    private readonly IGenericRepository<PanelOrder> _repository = repository ?? throw new ArgumentNullException(nameof(repository));

    public async Task<PaginatedList<GetOrdersDto>> Handle(GetOrdersQuery request,
        CancellationToken cancellationToken)
    {
        int ordersTotalNumber = await _repository.CountAsync(cancellationToken);

        IReadOnlyList<PanelOrder> orders = await _repository.GetPaginatedAsync(
            pageNumber: request.PageNumber,
            pageSize: request.PageSize,
            orderBy: query => query.OrderByDescending(order => order.CreatedAt),
            includes: query => query.Include(order => order.Account).ThenInclude(account =>account!.PanelProfile),
            cancellationToken: cancellationToken);

        List<GetOrdersDto> ordersDto = _mapper.Map<List<GetOrdersDto>>(orders);


        return new PaginatedList<GetOrdersDto>(ordersDto, ordersTotalNumber, request.PageNumber,
            request.PageSize);
    }
}
