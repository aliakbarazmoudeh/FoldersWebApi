namespace AbanPay.Application.Bank.Queries.GetBankById;

public record GetBankByIdQuery : IRequest<Result<PanelBank>>
{
    public int? BankId { get; set; }
}
