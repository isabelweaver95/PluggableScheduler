namespace PluggableScheduler.Patterns.Events;

public interface ISubscriber<in TEvent> where TEvent : IEvent
{
    void On(TEvent evt);
}

public sealed class EventBus
{
    private readonly Dictionary<Type, List<object>> _subs = new();

    public void Subscribe<TEvent>(ISubscriber<TEvent> sub) where TEvent : IEvent
    {
        var key = typeof(TEvent);
        if (!_subs.ContainsKey(key)) _subs[key] = new();
        _subs[key].Add(sub!);
    }

    public void Publish<TEvent>(TEvent evt) where TEvent : IEvent
    {
        if (_subs.TryGetValue(typeof(TEvent), out var list))
            foreach (var s in list.Cast<ISubscriber<TEvent>>())
                s.On(evt);
    }
}

public sealed class ConsoleNotifier : ISubscriber<TaskCompleted>
{
    public void On(TaskCompleted evt) => Console.WriteLine($"🔔 Completed: {evt.Task.Title}");
}
