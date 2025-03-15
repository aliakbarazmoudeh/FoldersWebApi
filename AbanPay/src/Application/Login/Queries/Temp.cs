using AbanPay.Application.Common.Enums;
using AbanPay.Application.Common.Interfaces;
using AbanPay.Application.Common.Models;
using AbanPay.Domain.Entities;

namespace AbanPay.Application.Login.Queries;

public record TempQuery : IRequest<Result>
{
    public required string Username { get; init; }
    public required string Password { get; init; }
}

public class TempQueryHandler(IApplicationDbContext context) : IRequestHandler<TempQuery, Result>
{
    private readonly IApplicationDbContext _context = context;

    public async Task<Result> Handle(TempQuery request, CancellationToken cancellationToken)
    {
        TempLogin? account = await _context.TempLogins.FirstOrDefaultAsync(x => x.Username == request.Username);

        if (account is null)
            return Result.Failure(["there is no account with this username"],ResultErrorType.NotFound);
        
        bool isValidPassoword = account.CheckPassword(request.Password);
        
        if(isValidPassoword is not true)
            return Result.Failure(["password is not valid"],ResultErrorType.BadRequest);

        return Result.Success();

    }
}
