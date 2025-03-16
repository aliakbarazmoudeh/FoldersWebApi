using AbanPay.Application.Bank.Commands.CreateBank;
using AbanPay.Application.Common.Enums;
using AbanPay.Application.Common.Models;

namespace AbanPay.Application.AutoMapperTest.Commands.CreateTest;

public class TestAutoMapperCommand : IRequest<Result<CompleteVersion>>
{
    public string? Name { get; init; }
    public string? Family {get; init; } 
}

public class CompleteVersion
{
    public required string Name { get; init; }
    public required string Family { get; init; }
    public required string FullName { get; init; }
}



public class TestAutoMapperCommandHandler(IValidator<TestAutoMapperCommand> validator, IMapper mapper) : IRequestHandler<TestAutoMapperCommand, Result<CompleteVersion>>
{
    private readonly IValidator<TestAutoMapperCommand> _validator = validator;
    private readonly IMapper _mapper = mapper;

    public async Task<Result<CompleteVersion>> Handle(TestAutoMapperCommand request, CancellationToken cancellationToken)
    {
        var isValidCommand = await _validator.ValidateAsync(request, cancellationToken);
        
        if(isValidCommand.IsValid is not true)
            return Result<CompleteVersion>.Failure(isValidCommand.Errors,ResultErrorType.BadRequest);
        
        var response = _mapper.Map<CompleteVersion>(request);
        
        
        
        
        return Result<CompleteVersion>.Success(response);
    }
}
