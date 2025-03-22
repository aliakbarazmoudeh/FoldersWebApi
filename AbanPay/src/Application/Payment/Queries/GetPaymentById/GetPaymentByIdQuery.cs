namespace AbanPay.Application.Payment.Queries.GetPaymentById;

public record GetPaymentByIdQuery : IRequest<Result<PanelPayment?>>
{
    public required int PaymentId { get; init; }
}
