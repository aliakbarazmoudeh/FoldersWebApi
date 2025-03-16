namespace AbanPay.Application.AutoMapperTest.Commands.CreateTest;

public class TestAutoMapperCommandValidator : AbstractValidator<TestAutoMapperCommand>
{
    public TestAutoMapperCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("name can not be empty")
            .NotNull().WithMessage("name can not be null")
            .Length(3, 100).WithMessage("length of name should be between 3 to 100");
        
        RuleFor(x => x.Family)
            .NotEmpty().WithMessage("family can not be empty")
            .NotNull().WithMessage("family can not be null")
            .Length(3, 100).WithMessage("length of name should be between 3 to 100");   
        
    }
}
