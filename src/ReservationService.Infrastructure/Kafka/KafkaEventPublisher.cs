using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Confluent.Kafka;
using Microsoft.Extensions.Options;
using ReservationService.Application.Abstractions;

namespace ReservationService.Infrastructure.Kafka;

public class KafkaEventPublisher : IEventPublisher
{
    private readonly IProducer<string, string> _producer;

    public KafkaEventPublisher(IOptions<KafkaOptions> options)
    {
        ProducerConfig config = new ProducerConfig
        {
            BootstrapServers = options.Value.BootstrapServers,
        };

        _producer = new ProducerBuilder<string, string>(config).Build();
    }

    public async Task PublishAsync<T>(string topic, T @event, CancellationToken cancellationToken)
        where T : class
    {
        string message = JsonSerializer.Serialize(@event);

        await _producer.ProduceAsync(
            topic,
            new Message<string, string>
            {
                Key = typeof(T).Name,
                Value = message,
            },
            cancellationToken);
    }
}
