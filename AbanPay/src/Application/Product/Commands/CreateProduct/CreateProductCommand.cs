using AbanPay.Application.Common.DTOs;

namespace AbanPay.Application.Product.Commands.CreateProduct;

public record CreateProductCommand : IRequest<Result>
{
    public required CreateProductDto Product { get; init; }
}
