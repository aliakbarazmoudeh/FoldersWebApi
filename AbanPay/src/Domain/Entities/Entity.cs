namespace AbanPay.Domain.Entities;

public abstract class Entity
{
    private readonly List<Event> _events = new();
    public ICollection<Event> GetDomainEvents() => _events;

    protected void RaiseEvent(Event domainEvent)
    {
        _events.Add(domainEvent);
    }
}
