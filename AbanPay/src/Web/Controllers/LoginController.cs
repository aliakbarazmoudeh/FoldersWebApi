using Microsoft.AspNetCore.Mvc;
using AbanPay.Application.Common.Models;
using AbanPay.Application.Login.Queries;
using AbanPay.Web.Utilities;

namespace AbanPay.Web.Controllers;

[ApiController]
[Route("api/login")]
public class LoginController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;


    [HttpPost("temp")]
    public async Task<IActionResult> Temp(TempQuery query)
    {
        Result isValidLogin = await _mediator.Send(query);

        if (isValidLogin.Succeeded is not true)
            return ResultMapper.ToActionResult(isValidLogin,this);
                
        return Ok(new {msg = "login success"});
    }
    

}
