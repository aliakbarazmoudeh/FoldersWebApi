namespace AbanPay.Application.Product.Queries.GetProductById;

public class GetProductByIdQueryValidator : AbstractValidator<GetProductByIdQuery>
{
    public GetProductByIdQueryValidator()
    {
        RuleFor(q => q.ProductId)
            .GreaterThan(0).WithMessage("Product ID should be greater than 0");
    }
}
