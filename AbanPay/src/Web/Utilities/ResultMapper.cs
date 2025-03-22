using Microsoft.AspNetCore.Mvc;
using AbanPay.Application.Common.Enums;
using AbanPay.Application.Common.Models;

namespace AbanPay.Web.Utilities;

public static class ResultMapper
{
    public static IActionResult ToActionResult(Result result, ControllerBase controller)
    {
        if (result.Succeeded)
            throw new ArgumentException("ToActionResult should only be called for failed results.", nameof(result));

        return result.ErrorType switch
        {
            ResultErrorType.NotFound => controller.NotFound(new { Errors = result.Errors }),
            ResultErrorType.BadRequest => controller.BadRequest(new { Errors = result.Errors }),
            ResultErrorType.Unauthorized => controller.Unauthorized(new { Errors = result.Errors }),
            ResultErrorType.GeneralError => controller.StatusCode(500, new { Errors = result.Errors }),
            _ => controller.StatusCode(500, new { Errors = result.Errors }) // Fallback for unhandled cases
        };
    }
    
    public static IActionResult ToActionResult<T>(Result<T> result, ControllerBase controller)
    {
        if (result.Succeeded)
            throw new ArgumentException("ToActionResult should only be called for failed results.", nameof(result));

        return result.ErrorType switch
        {
            ResultErrorType.NotFound => controller.NotFound(new { Errors = result.Errors }),
            ResultErrorType.BadRequest => controller.BadRequest(new { Errors = result.Errors }),
            ResultErrorType.Unauthorized => controller.Unauthorized(new { Errors = result.Errors }),
            ResultErrorType.GeneralError => controller.StatusCode(500, new { Errors = result.Errors }),
            _ => controller.StatusCode(500, new { Errors = result.Errors }) // Fallback for unhandled cases
        };
    }
}
