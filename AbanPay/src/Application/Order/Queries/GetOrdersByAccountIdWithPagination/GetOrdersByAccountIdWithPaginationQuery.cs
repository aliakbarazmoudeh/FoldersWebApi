namespace AbanPay.Application.Order.Queries.GetOrdersByAccountIdWithPagination;

public class GetOrdersByAccountIdWithPaginationQuery : IRequest<PaginatedList<GetOrdersByAccountIdWithPaginationDto>>
{
    // public int? AccountId { get; init; }
    public required int PageNumber { get; init; } = 1;
    public required int PageSize { get; init; } = 15;
}
