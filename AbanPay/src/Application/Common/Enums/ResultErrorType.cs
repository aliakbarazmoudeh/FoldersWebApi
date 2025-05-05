namespace AbanPay.Application.Common.Enums;

public enum ResultErrorType
{
    Success,         // Default for successful operations
    NotFound,        // Resource not found (e.g., username doesn't exist)
    BadRequest,      // Invalid input (e.g., wrong password)
    Unauthorized,    // Authentication/authorization failure
    InternalServer,
    DatabaseError,
    OperationCanceled,
    GeneralError     // Catch-all for unspecified errors
    ,
    DatabaseError,
    OperationCanceled
}
