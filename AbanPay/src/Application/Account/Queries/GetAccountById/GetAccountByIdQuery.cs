using AbanPay.Application.DTOs.Account;


namespace AbanPay.Application.Account.Queries.GetAccountById;

public record GetAccountByIdQuery(int AccountId) : IRequest<Result<AccountIncludeProfileDto>>
{
    public required int AccountId { get; init; } = AccountId;
}
