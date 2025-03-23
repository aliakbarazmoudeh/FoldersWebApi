namespace AbanPay.Application.Bank.Commands.UpdateBank;

public class UpdateBankCommandHandler(IApplicationDbContext context, IMapper mapper)
    : IRequestHandler<UpdateBankCommand, Result>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));
    private readonly IMapper _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));


    public async Task<Result> Handle(UpdateBankCommand request, CancellationToken cancellationToken)
    {
        PanelBank? bank = await _context.PanelBanks.FirstOrDefaultAsync(x => x.Id == request.BankId, cancellationToken);

        if (bank is null)
            return Result.Failure(["there is no bank with this id"], ResultErrorType.NotFound);

        bank = _mapper.Map<PanelBank>(request);

        try
        {
            _context.PanelBanks.Update(bank);
            await _context.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception)
        {
            return Result.Failure(["An error occured while updating the bank"], ResultErrorType.InternalServer);
        }
    }
}
