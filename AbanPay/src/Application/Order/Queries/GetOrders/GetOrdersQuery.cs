namespace AbanPay.Application.Order.Queries.GetOrders;

public record GetOrdersQuery : IRequest<PaginatedList<GetOrdersIncludeProductDto>>
{
    public required int PageNumber { get; init; } = 1;
    public required int PageSize { get; init; } = 15;
}
