namespace CAT.Domain.Events;

public record ProductAddedEvent(Guid Id, string Name, decimal Price) : IEventOrMessage;
