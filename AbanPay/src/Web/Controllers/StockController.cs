using AbanPay.Application.Product.Commands.CreateStock;
using AbanPay.Application.Product.Commands.UpdateProductById;
using AbanPay.Application.Product.Queries.GetProductById;
using AbanPay.Application.Product.Queries.GetProducts;

namespace AbanPay.Web.Controllers;

[ApiController]
[Route("api/stocks")]
public class StockController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpGet("{ProductId}")]
    public async Task<IActionResult> GetStockById([FromRoute] GetStockByIdQuery query,
        CancellationToken cancellationToken)
    {
        Result<PanelStock> result = await _mediator.Send(query, cancellationToken);

        if (result.Succeeded is not true)
            return ResultMapper.ToActionResult(result, this);

        return Ok(result.Value);
    }

    [HttpGet]
    public async Task<IActionResult> GetStocksWithPagination([FromQuery] GetStocksQuery query)
    {
        return Ok(await _mediator.Send(query));
    }

    [HttpPost]
    public async Task<IActionResult> CreateStock([FromBody] CreateStockCommand command)
    {
        Result result = await _mediator.Send(command);

        if (result.Succeeded is false)
            return ResultMapper.ToActionResult(result, this);

        return Ok(new { msg = "Product created successfully" });
    }

    [HttpPut]
    public async Task<IActionResult> UpdateStockById([FromBody] UpdateStockByIdCommand command,
        CancellationToken cancellationToken)
    {
        Result result = await _mediator.Send(command, cancellationToken);

        if (result.Succeeded is false)
            return ResultMapper.ToActionResult(result, this);

        return Ok(new { msg = "Product updated successfully" });
    }
}
