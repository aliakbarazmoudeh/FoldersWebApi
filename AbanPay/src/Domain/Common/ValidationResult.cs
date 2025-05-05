using FluentValidation.Results;

namespace AbanPay.Domain.Common;

public class ValidationResult
{
    
}

public class ValidationResult<T>
{
    internal ValidationResult(bool succeeded, T? value, List<string> errors)
    {
        Succeeded = succeeded;
        Value = value;
        Errors = errors.ToArray();
    }

    public bool Succeeded { get; init; }

    public T? Value { get; init; }

    public string[] Errors { get; init; }

    public static ValidationResult<T> Success(T value)
    {
        return new ValidationResult<T>(true, value, new List<string>());
    }

    public static ValidationResult<T> Failure(List<string> errors)
    {
        return new ValidationResult<T>(false, default, errors);
    }
}
