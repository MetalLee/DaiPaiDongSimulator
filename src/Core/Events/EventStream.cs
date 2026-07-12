namespace NightHongKong.Core.Events;

public sealed class EventStream : IEventStream
{
    private readonly object _gate = new();
    private readonly Dictionary<Type, List<Subscription>> _subscriptions = new();

    public IDisposable Subscribe<TEvent>(Action<TEvent> handler) where TEvent : notnull
    {
        ArgumentNullException.ThrowIfNull(handler);

        var subscription = new Subscription<TEvent>(this, handler);
        lock (_gate)
        {
            if (!_subscriptions.TryGetValue(typeof(TEvent), out var subscribers))
            {
                subscribers = new List<Subscription>();
                _subscriptions.Add(typeof(TEvent), subscribers);
            }

            subscribers.Add(subscription);
        }

        return subscription;
    }

    public void Publish<TEvent>(TEvent @event) where TEvent : notnull
    {
        ArgumentNullException.ThrowIfNull(@event);

        Subscription[] subscribers;
        lock (_gate)
        {
            if (!_subscriptions.TryGetValue(typeof(TEvent), out var registered) || registered.Count == 0)
            {
                return;
            }

            subscribers = registered.ToArray();
        }

        List<Exception>? failures = null;
        foreach (var subscriber in subscribers)
        {
            try
            {
                subscriber.Invoke(@event);
            }
            catch (Exception exception)
            {
                failures ??= new List<Exception>();
                failures.Add(exception);
            }
        }

        if (failures is not null)
        {
            throw new AggregateException("One or more event subscribers failed.", failures);
        }
    }

    private void Unsubscribe(Subscription subscription)
    {
        lock (_gate)
        {
            if (!_subscriptions.TryGetValue(subscription.EventType, out var subscribers))
            {
                return;
            }

            subscribers.Remove(subscription);
            if (subscribers.Count == 0)
            {
                _subscriptions.Remove(subscription.EventType);
            }
        }
    }

    private abstract class Subscription : IDisposable
    {
        private EventStream? _owner;

        protected Subscription(EventStream owner, Type eventType)
        {
            _owner = owner;
            EventType = eventType;
        }

        public Type EventType { get; }

        public abstract void Invoke(object @event);

        public void Dispose()
        {
            var owner = Interlocked.Exchange(ref _owner, null);
            owner?.Unsubscribe(this);
        }
    }

    private sealed class Subscription<TEvent> : Subscription where TEvent : notnull
    {
        private readonly Action<TEvent> _handler;

        public Subscription(EventStream owner, Action<TEvent> handler)
            : base(owner, typeof(TEvent))
        {
            _handler = handler;
        }

        public override void Invoke(object @event) => _handler((TEvent)@event);
    }
}
