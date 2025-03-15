using Microsoft.AspNetCore.Mvc;
using AbanPay.Application.Common.Models;
using AbanPay.Application.Product.Commands.CreateProduct;
using AbanPay.Application.Product.Commands.UpdateProductById;
using AbanPay.Application.Product.Queries.GetProductById;
using AbanPay.Application.Product.Queries.GetProductWithPagination;
using AbanPay.Domain.Entities;
using AbanPay.Web.Utilities;

namespace AbanPay.Web.Controllers;

[ApiController]
[Route("api/products")]
public class ProductController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpGet("{ProductId}")]
    public async Task<IActionResult> GetProductById([FromRoute] GetProductByIdQuery query)
    {
        if (query.ProductId is null)
            return BadRequest(new { errors = (string[]) ["product id is required"] });
        
        PanelProduct? product = await _mediator.Send(query);
        
        if (product is null)
            return NotFound(new { msg = "no Product found with this id" });
        
        return Ok(product);
    }

    [HttpGet]
    public async Task<ActionResult> GetProductsWithPagination([FromQuery] GetProductsWithPaginationQuery query)
    {
        return Ok(await _mediator.Send(query));
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductCommand command)
    {
        Result result = await _mediator.Send(command);
        
        if (result.Succeeded is false)
            return ResultMapper.ToActionResult(result,this);

        return Ok(new { msg = "Product created successfully" });
    }

    [HttpPut]
    public async Task<IActionResult> UpdateProductById([FromBody] UpdateProductByIdCommand command)
    {
        Result result = await _mediator.Send(command);
        
        if (result.Succeeded is false)
            return ResultMapper.ToActionResult(result,this);
        
        return Ok(new { msg = "Product updated successfully" });
    }
}
