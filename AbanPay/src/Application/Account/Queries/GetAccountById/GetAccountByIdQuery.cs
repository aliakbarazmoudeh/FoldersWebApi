namespace AbanPay.Application.Account.Queries.GetAccountById;

public record GetAccountByIdQuery(int AccountId) : IRequest<Result<AccountDto>>
{
    public required int AccountId { get; init; } = AccountId;
}
