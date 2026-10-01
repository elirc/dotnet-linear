using System.Threading.Channels;
using NetLinear.Application.Abstractions;
using NetLinear.Domain.Common;

namespace NetLinear.Infrastructure.Notifications;

public sealed class NotificationFanOutChannel : INotificationFanOutQueue
{
    private readonly Channel<IDomainEvent> _channel = Channel.CreateUnbounded<IDomainEvent>();

    public ChannelReader<IDomainEvent> Reader => _channel.Reader;

    public async ValueTask EnqueueAsync(IDomainEvent domainEvent, CancellationToken cancellationToken)
    {
        await _channel.Writer.WriteAsync(domainEvent, cancellationToken);
    }
}
