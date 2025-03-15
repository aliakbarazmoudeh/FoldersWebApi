using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AbanPay.Application.Bank.Commands.CreateBank;
using AbanPay.Application.Bank.Commands.UpdateBank;
using AbanPay.Application.Bank.Queries.GetBankById;
using AbanPay.Application.Bank.Queries.GetBanksWithPagination;
using AbanPay.Application.Common.Models;
using AbanPay.Domain.Entities;
using AbanPay.Web.Utilities;


namespace AbanPay.Web.Controllers;

[ApiController]
[Route("api/banks")]
public class BanksController(IMediator mediator)
    : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpGet("{BankId}")]
    public async Task<IActionResult> GetBankById([FromRoute] GetBankByIdQuery query)
    {
        if (query.BankId is null)
            return BadRequest(new { errors = (string[]) ["bank id is required"] });

        PanelBank? bank = await _mediator.Send(query);

        if (bank is null)
            return NotFound(new { msg = "no bank found with this Id" });

        return Ok(bank);
    }

    [HttpGet]
    public async Task<IActionResult> GetBanksWithPagination([FromQuery] GetBanksWithPaginationQuery query)
    {
        return Ok(await _mediator.Send(query));
    }

    [HttpPost]
    public async Task<IActionResult> CreateBank([FromBody] CreateBankCommand command)
    {
        Result result = await _mediator.Send(command);

        if (result.Succeeded is not true)
            return ResultMapper.ToActionResult(result, this);

        return Ok(new {msg = "success"});
    }

    [HttpPut]
    public async Task<IActionResult> UpdateBank([FromBody] UpdateBankCommand command)
    {
        Result result = await _mediator.Send(command);

        if (result.Succeeded is false)
            return ResultMapper.ToActionResult(result, this);

        return Ok(new { msg = "bank updated successfully" });
    }
}
