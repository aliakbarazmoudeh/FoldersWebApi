using MediatR;

namespace AbanPay.Domain.TestEntities;

public partial class Todo : Entity
{
    public string Title { get; private set; }
    public string Description { get; private set; }
    public bool IsDone { get; private set; }
    
    public static Todo Create(string title, string description)
    {
        Todo entity = new Todo
        {
            Title = title,
            Description = description
        };
        
        entity.RaiseEvent(new TodoCreatedEvent(entity));
        
        return entity;
    }

    public void MarkAsDone()
    {
        IsDone = true;
    }
    
    

    private Todo(string title, string description)
    {
        Title = title;
        Description = description;
        IsDone = false;
    }

    private Todo()
    {
        Title = string.Empty;
        Description = string.Empty;
    } // Required by EF Core for entity creation
}
