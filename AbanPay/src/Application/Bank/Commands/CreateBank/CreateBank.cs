using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using AbanPay.Application.Common.Enums;
using AbanPay.Application.Common.Interfaces;
using AbanPay.Application.Common.Models;
using AbanPay.Domain.Entities;

namespace AbanPay.Application.Bank.Commands.CreateBank;

public class CreateBankCommand : IRequest<Result>
{
    public required string BankName { get; set; } = null!;

    public string Cardnum { get; set; } = null!;

    public string Owner { get; set; } = null!;

    public string AccountNumber { get; set; } = null!;

    public string Shaba { get; set; } = null!;
}

public class CreateBankCommandHandler(IApplicationDbContext context, IValidator<CreateBankCommand> validator)
    : IRequestHandler<CreateBankCommand, Result>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));

    private readonly IValidator<CreateBankCommand> _validator =
        validator ?? throw new ArgumentNullException(nameof(validator));

    public async Task<Result> Handle(CreateBankCommand request, CancellationToken cancellationToken)
    {
        // var isValidBankAccount = await _validator.ValidateAsync(request, cancellationToken);
        //
        // if (!isValidBankAccount.IsValid)
        //     return Result.Failure(["bank information are not valid"],ResultErrorType.BadRequest);

        PanelBank newBank = new PanelBank
        {
            BankName = request.BankName,
            Cardnum = request.Cardnum,
            AccountNumber = request.AccountNumber,
            Owner = request.Owner,
            Shaba = request.Shaba,
        };

        try
        {
            await _context.PanelBanks.AddAsync(newBank, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception)
        {
            return Result.Failure(["Database operation failed"], ResultErrorType.InternalServer);
        }
    }
}
