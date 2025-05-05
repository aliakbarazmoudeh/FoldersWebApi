using AbanPay.Application.DTOs.Base;

namespace AbanPay.Application.Transaction.Commands.UpdateTransactionById;

public class UpdateTransactionByIdCommand : IRequest<Result>
{
    public required int TransactionId { get; set; }
    public required TransactionBaseDto NewTransaction { get; set; }
}
