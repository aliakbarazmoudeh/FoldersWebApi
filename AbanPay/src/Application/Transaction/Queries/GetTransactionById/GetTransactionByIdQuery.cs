namespace AbanPay.Application.Transaction.Queries.GetTransactionById;

public record GetTransactionByIdQuery : IRequest<Result<PanelTransaction?>>
{
    public required int TransactionId { get; set; }
}
