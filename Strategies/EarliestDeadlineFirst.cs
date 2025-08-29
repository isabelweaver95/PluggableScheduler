namespace PluggableScheduler.Strategies;

using PluggableScheduler.Domain;

public sealed class EarliestDeadlineFirst : ISchedulingStrategy
{
    public string Name => "EarliestDeadlineFirst";
    public IEnumerable<TaskItem> Order(IEnumerable<TaskItem> tasks, DateTime now) =>
        tasks.Where(t => !t.Completed)
             .OrderBy(t => t.Due ?? DateTime.MaxValue)
             .ThenBy(t => t.Priority);
}
