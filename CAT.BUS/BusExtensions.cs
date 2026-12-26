using CAT.Application.Contracts.ServiceBus;
using CAT.BUS.Consumers;
using CAT.Domain.Constants;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CAT.BUS
{
    public static class BusExtensions
    {
        public static void AddBus(this IServiceCollection services, IConfiguration configuration)
        {
            var serviceBusUrl = configuration.GetConnectionString("RabbitMQ")!;
            var rabbitMQUser = configuration.GetSection("RabbitMQ:Username").Value!;
            var rabbitMQPassword = configuration.GetSection("RabbitMQ:Password").Value!;

            services.AddScoped<IServiceBus, ServiceBus>();

            services.AddMassTransit(opt =>
            {
                opt.AddConsumer<ProductAddedEventConsumer>();
                opt.UsingRabbitMq((ctx, cfg) =>
                {
                    cfg.Host(new Uri(serviceBusUrl), h =>
                    {
                        h.Username(rabbitMQUser);
                        h.Password(rabbitMQPassword);
                    });

                    cfg.ReceiveEndpoint(ServiceBusConst.ProductAddedEventQueueName, e =>
                    {
                        e.ConfigureConsumer<ProductAddedEventConsumer>(ctx);
                    });
                });
            });
        }
    }
}
