namespace ArchPZ.Demo.Application.Events;

public interface IEventBus
{
    Task PublishAsync<TEvent>(TEvent evt, CancellationToken ct);
}

public interface IEventHandler<in TEvent>
{
    Task HandleAsync(TEvent evt, CancellationToken ct);
}
