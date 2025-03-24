using AbanPay.Application.Product.Commands.CreateProduct;
using AbanPay.Application.Product.Commands.UpdateProductById;
using AbanPay.Application.Product.Queries.GetProductById;
using AbanPay.Application.Product.Queries.GetProductsWithPagination;

namespace AbanPay.Web.Controllers;

[ApiController]
[Route("api/products")]
public class ProductController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpGet("{ProductId}")]
    public async Task<IActionResult> GetProductById([FromRoute] GetProductByIdQuery query,
        CancellationToken cancellationToken)
    {
        Result<PanelProduct> result = await _mediator.Send(query, cancellationToken);

        if (result.Succeeded is not true)
            return ResultMapper.ToActionResult(result, this);

        return Ok(result.Value);
    }

    [HttpGet]
    public async Task<IActionResult> GetProductsWithPagination([FromQuery] GetProductsWithPaginationQuery query)
    {
        return Ok(await _mediator.Send(query));
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductCommand command)
    {
        Result result = await _mediator.Send(command);

        if (result.Succeeded is false)
            return ResultMapper.ToActionResult(result, this);

        return Ok(new { msg = "Product created successfully" });
    }

    [HttpPut]
    public async Task<IActionResult> UpdateProductById([FromBody] UpdateProductByIdCommand command,
        CancellationToken cancellationToken)
    {
        Result result = await _mediator.Send(command, cancellationToken);

        if (result.Succeeded is false)
            return ResultMapper.ToActionResult(result, this);

        return Ok(new { msg = "Product updated successfully" });
    }
}
