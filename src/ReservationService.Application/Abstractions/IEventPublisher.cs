using System.Threading;
using System.Threading.Tasks;

namespace ReservationService.Application.Abstractions;

public interface IEventPublisher
{
    Task PublishAsync<T>(string topic, T @event, CancellationToken cancellationToken)
        where T : class;
}
