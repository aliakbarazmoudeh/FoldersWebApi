using AbanPay.Application.Order.Queries.GetOrders;

namespace AbanPay.Web.Controllers;


[ApiController]
[Route("todos")]
public class TodoController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator?? throw new ArgumentNullException(nameof(mediator));

    // public async Task<IActionResult> CreateTodo(CreateTodoCommand command)
    // {
    //     
    // }
}
