using AbanPay.Application.Common.Enums;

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

    public static Result Failure(IEnumerable<string> errors, ResultErrorType errorType)
    {
        return new Result(false, errors, errorType);
    }
}
