namespace AbanPay.Application.Account.Queries.GetAccountById;

public class GetAccountByIdQuery : IRequest<Result<PanelAccount>>
{
    public required int AccountId { get; init; }
}
