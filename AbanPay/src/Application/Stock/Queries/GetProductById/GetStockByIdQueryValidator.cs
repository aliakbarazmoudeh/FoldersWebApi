namespace AbanPay.Application.Product.Queries.GetProductById;

public class GetStockByIdQueryValidator : AbstractValidator<GetStockByIdQuery>
{
    public GetStockByIdQueryValidator()
    {
        RuleFor(q => q.StockId)
            .GreaterThan(0).WithMessage("Product ID should be greater than 0");
    }
}
