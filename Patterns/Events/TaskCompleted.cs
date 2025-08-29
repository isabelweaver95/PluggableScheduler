namespace PluggableScheduler.Patterns.Events;

using PluggableScheduler.Domain;

public sealed class TaskCompleted : IEvent
{
    public TaskItem Task { get; }
    public TaskCompleted(TaskItem task) => Task = task;
}
