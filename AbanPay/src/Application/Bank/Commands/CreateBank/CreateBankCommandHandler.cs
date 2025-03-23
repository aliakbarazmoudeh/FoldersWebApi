using AbanPay.Application.Common.Enums;

namespace AbanPay.Application.Bank.Commands.CreateBank;

public class CreateBankCommandHandler(IApplicationDbContext context, IMapper mapper)
    : IRequestHandler<CreateBankCommand, Result>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));
    private readonly IMapper _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));

    public async Task<Result> Handle(CreateBankCommand request, CancellationToken cancellationToken)
    {
        PanelBank newBank = _mapper.Map<PanelBank>(request);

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
