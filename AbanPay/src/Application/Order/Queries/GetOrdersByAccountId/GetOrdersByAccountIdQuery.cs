namespace AbanPay.Application.Order.Queries.GetOrdersByAccountId;

public record GetOrdersByAccountIdQuery : IRequest<Result<PaginatedList<PanelOrder>>>
{
    public required int AccountId { get; set; }
    public required int PageNumber { get; init; } = 1;
    public required int PageSize { get; init; } = 15;
}
