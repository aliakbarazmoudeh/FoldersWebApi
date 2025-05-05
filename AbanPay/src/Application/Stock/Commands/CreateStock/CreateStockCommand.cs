using AbanPay.Application.DTOs.Stock;

namespace AbanPay.Application.Product.Commands.CreateStock;

public record CreateStockCommand : IRequest<Result>
{
    public required CreateStockCommandDto StockCommand { get; init; }
}
