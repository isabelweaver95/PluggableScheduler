namespace PluggableScheduler.Strategies;

using PluggableScheduler.Domain;

public sealed class PomodoroStyle : ISchedulingStrategy
{
    public string Name => "PomodoroStyle";
    public IEnumerable<TaskItem> Order(IEnumerable<TaskItem> tasks, DateTime now) =>
        tasks.Where(t => !t.Completed)
             .OrderBy(t => t.EstimateMinutes <= 25 ? 0 : 1)
             .ThenBy(t => t.Urgency(now));
}
