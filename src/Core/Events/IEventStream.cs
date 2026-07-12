namespace NightHongKong.Core.Events;

public interface IEventStream
{
    IDisposable Subscribe<TEvent>(Action<TEvent> handler) where TEvent : notnull;

    void Publish<TEvent>(TEvent @event) where TEvent : notnull;
}
