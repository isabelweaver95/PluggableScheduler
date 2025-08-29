namespace PluggableScheduler.Strategies;

using PluggableScheduler.Domain;

public interface ISchedulingStrategy
{
    string Name { get; }
    IEnumerable<TaskItem> Order(IEnumerable<TaskItem> tasks, DateTime now);
}
