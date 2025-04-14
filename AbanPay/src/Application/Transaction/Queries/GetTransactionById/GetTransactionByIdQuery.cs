namespace AbanPay.Application.Transaction.Queries.GetTransactionById;

public record GetTransactionByIdQuery : IRequest<Result<GetTransactionByIdDto?>>
{
    public required int TransactionId { get; set; }
}
