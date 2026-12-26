using CAT.Domain.Events;

namespace CAT.Application.Contracts.ServiceBus
{
    public interface IServiceBus
    {
        Task PublishAsync<T>(T @event, CancellationToken cancellationToken = default) where T : IEventOrMessage;
        Task SendAsync<T>(T @event, string queueName, CancellationToken cancellationToken = default) where T : IEventOrMessage;
    }
}
