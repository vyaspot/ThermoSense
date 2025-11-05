using System.Collections.Concurrent;

namespace ThermoSense.Notifications;

public sealed class Messenger
{
    private static readonly Lazy<Messenger> _instance = new(() => new Messenger());
    public static Messenger Instance => _instance.Value;

    private readonly ConcurrentDictionary<Type, List<Delegate>> _subscribers = new();
    private readonly ConcurrentDictionary<Type, object?> _lastMessages = new();

    private Messenger() { }

    public void Subscribe<TMessage>(Action<TMessage> handler, bool replayLast = true)
    {
        var type = typeof(TMessage);

        _subscribers.AddOrUpdate(
            type,
            _ => new List<Delegate> { handler },
            (_, list) =>
            {
                lock (list)
                {
                    list.Add(handler);
                }
                return list;
            });

        if (replayLast && _lastMessages.TryGetValue(type, out var last) && last is TMessage msg)
        {
            handler(msg);
        }
    }

    public void Unsubscribe<TMessage>(Action<TMessage> handler)
    {
        var type = typeof(TMessage);
        if (_subscribers.TryGetValue(type, out var list))
        {
            lock (list)
            {
                list.Remove(handler);
            }
        }
    }

    public void Publish<TMessage>(TMessage message)
    {
        var type = typeof(TMessage);
        _lastMessages[type] = message;

        if (_subscribers.TryGetValue(type, out var list))
        {
            List<Delegate> snapshot;
            lock (list)
            {
                snapshot = new List<Delegate>(list);
            }

            foreach (var subscriber in snapshot)
            {
                if (subscriber is Action<TMessage> action)
                {
                    action(message);
                }
            }
        }
    }
}
