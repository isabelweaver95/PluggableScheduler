namespace PluggableScheduler.Application;

using PluggableScheduler.Domain;
using PluggableScheduler.Infrastructure;
using PluggableScheduler.Patterns.Commands;
using PluggableScheduler.Patterns.Events;
using PluggableScheduler.Strategies;

public sealed class Scheduler
{
    private readonly ITaskRepository _repo;
    private readonly EventBus _bus;
    private readonly List<TaskItem> _tasks;

    public ISchedulingStrategy Strategy { get; private set; }

    public Scheduler(ITaskRepository repo, EventBus bus, ISchedulingStrategy strategy)
    {
        _repo = repo;
        _bus  = bus;
        Strategy = strategy;
        _tasks = _repo.LoadAll();
    }

    public void SetStrategy(ISchedulingStrategy strategy) => Strategy = strategy;
    public IEnumerable<TaskItem> All() => _tasks;

    public void Add(TaskItem task)
    {
        //add task
        _tasks.Add(task);
        _repo.SaveAll(_tasks);
    }

    public IEnumerable<TaskItem> PlanToday(DateTime now) => Strategy.Order(_tasks, now);

    public void Complete(TaskItem task, CommandManager commands) =>
        commands.Run(new CompleteTaskCommand(task, _bus));

    public void Save() => _repo.SaveAll(_tasks);
}
