using NetLinear.Domain.Common;

namespace NetLinear.Application.Abstractions;

public interface INotificationFanOutQueue
{
    ValueTask EnqueueAsync(IDomainEvent domainEvent, CancellationToken cancellationToken);
}
