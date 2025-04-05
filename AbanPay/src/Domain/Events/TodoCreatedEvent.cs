using AbanPay.Domain.TestEntities;
using MediatR;

namespace AbanPay.Domain.Events;

public class TodoCreatedEvent(Todo todo) : Event
{
    public Todo Todo { get;} = todo;
    public DateTime CreatedDate { get;} = DateTime.Now;
}
