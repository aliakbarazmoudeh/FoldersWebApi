using AbanPay.Application.Common.DTOs.Product;

namespace AbanPay.Application.Product.Commands.CreateStock;

public record CreateStockCommand : IRequest<Result>
{
    public required CreateStockCommandDto StockCommand { get; init; }
}
