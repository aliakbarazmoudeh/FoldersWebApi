using AbanPay.Application.Common.Enums;
using FluentValidation.Results;

namespace AbanPay.Application.Common.Models;

public class Result
{
    internal Result(bool succeeded, IEnumerable<string> errors, ResultErrorType? resultErrorType)
    {
        Succeeded = succeeded;
        Errors = errors.ToArray();
        ErrorType = resultErrorType;
    }

    public bool Succeeded { get; init; }

    public string[] Errors { get; init; }
    
    public ResultErrorType? ErrorType { get; init; }

    public static Result Success()
    {
        return new Result(true, Array.Empty<string>(),null);
    }

    public static Result Failure(List<string> errors, ResultErrorType errorType)
    {
        return new Result(false, errors, errorType);
    }
    
    public static Result Failure(IEnumerable<ValidationFailure> errors, ResultErrorType errorType)
    {
        var errorMessages = errors.Select(e => e.ErrorMessage);
        return new Result(false, errorMessages, errorType);
    }
}

public class Result<T>
{
    internal Result(bool succeeded, T? value, IEnumerable<string> errors, ResultErrorType? resultErrorType)
    {
        Succeeded = succeeded;
        Value = value;
        Errors = errors.ToArray();
        ErrorType = resultErrorType;
    }

    public bool Succeeded { get; init; }

    public T? Value { get; init; }

    public string[] Errors { get; init; }
    
    public ResultErrorType? ErrorType { get; init; }

    public static Result<T> Success(T value)
    {
        return new Result<T>(true, value, Array.Empty<string>(), null);
    }

    public static Result<T> Failure(List<string> errors, ResultErrorType errorType)
    {
        return new Result<T>(false, default, errors, errorType);
    }
    
    public static Result<T> Failure(IEnumerable<ValidationFailure> errors, ResultErrorType errorType)
    {
        var errorMessages = errors.Select(e => e.ErrorMessage);
        return new Result<T>(false, default, errorMessages, errorType);
    }
}
