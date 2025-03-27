using AbanPay.Application.Common.DTOs;
using AbanPay.Application.Common.DTOs.Product;

namespace AbanPay.Application.Product.Commands.CreateProduct;

public record CreateProductCommand : IRequest<Result>
{
    public required CreateProductCommandDto ProductCommand { get; init; }
}
