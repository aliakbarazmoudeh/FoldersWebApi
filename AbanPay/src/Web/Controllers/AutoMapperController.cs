using AbanPay.Application.AutoMapperTest.Commands.CreateTest;
using AbanPay.Application.Common.Models;
using Microsoft.AspNetCore.Mvc;

namespace AbanPay.Web.Controllers;

[ApiController]
[Route("autoMapper")]
public class AutoMapperController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpGet("test")]
    public async Task<IActionResult> Test([FromQuery]TestAutoMapperCommand command)
    {
        
        Result<CompleteVersion> result = await _mediator.Send(command);
        
        return Ok(result);
    }
}
