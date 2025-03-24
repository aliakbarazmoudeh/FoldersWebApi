namespace AbanPay.Application.Order.Queries.GetOrderById;

public class GetOrderByIdQueryValidator : AbstractValidator<GetOrderByIdQuery>
{
    public GetOrderByIdQueryValidator ()
    {
        RuleFor(q => q.OrderId)
            .GreaterThan(0).WithMessage("Order ID must be greater than 0");
        
        
    }
}
