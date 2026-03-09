namespace MechanicShop.Domain.Common;

public abstract class Entity
{
    public Guid Id { get; }
    private readonly List<DomainEVent> _domainEvents = [];

    protected Entity()
    { }
    protected Entity(Guid id)
    {
        Id = id == Guid.Empty ? Guid.NewGuid() : id;
    }

    public void AddDomainEvent(DomainEVent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    public void RemoveDomainEvent(DomainEVent domainEvent)
    {
        _domainEvents.Remove(domainEvent);
    }

    public void ClearDomainEvents(DomainEVent domainEvent)
    {
        _domainEvents.Clear() ;
    }
}