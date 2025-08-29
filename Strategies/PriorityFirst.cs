namespace PluggableScheduler.Strategies;

using PluggableScheduler.Domain;

public sealed class PriorityFirst : ISchedulingStrategy
{
    public string Name => "PriorityFirst";
    public IEnumerable<TaskItem> Order(IEnumerable<TaskItem> tasks, DateTime now) =>
        tasks.Where(t => !t.Completed)
             .OrderBy(t => t.Priority)
             .ThenBy(t => t.Urgency(now));
}
