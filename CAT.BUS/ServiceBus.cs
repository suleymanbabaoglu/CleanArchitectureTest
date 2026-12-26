using CAT.Application.Contracts.ServiceBus;
using CAT.Domain.Events;
using MassTransit;

namespace CAT.BUS
{
    public class ServiceBus(IPublishEndpoint publishEndpoint, ISendEndpointProvider sendEndpointProvider) : IServiceBus
    {
        public async Task PublishAsync<T>(T @event, CancellationToken cancellationToken = default) where T : IEventOrMessage
        {
            await publishEndpoint.Publish(@event, cancellationToken);
        }

        public async Task SendAsync<T>(T @event, string queueName, CancellationToken cancellationToken = default) where T : IEventOrMessage
        {
            var endPoint = await sendEndpointProvider.GetSendEndpoint(new Uri($"queue:{queueName}"));

            await endPoint.Send(@event, cancellationToken);
        }
    }
}
