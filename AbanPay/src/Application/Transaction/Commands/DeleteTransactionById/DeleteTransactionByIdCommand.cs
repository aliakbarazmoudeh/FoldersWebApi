namespace AbanPay.Application.Transaction.Commands.DeleteTransactionById;

public class DeleteTransactionByIdCommand : IRequest<Result>
{
    public required int TransactionId { get; init; }    
}
