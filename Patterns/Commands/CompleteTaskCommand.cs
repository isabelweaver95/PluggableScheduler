namespace PluggableScheduler.Patterns.Commands;

using PluggableScheduler.Domain;
using PluggableScheduler.Patterns.Events;

public sealed class CompleteTaskCommand : IUndoableCommand
{
    private readonly TaskItem _task;
    private readonly EventBus _bus;
    private bool _prev;

    public string Label => $"Complete: {_task.Title}";

    public CompleteTaskCommand(TaskItem task, EventBus bus)
    {
        _task = task;
        _bus  = bus;
    }

    public void Execute()
    {
        //complete the task
        _prev = _task.Completed;
        _task.MarkComplete();
        _bus.Publish(new TaskCompleted(_task));
    }

    public void Undo()
    {
        if (!_prev) _task.MarkIncomplete();
    }
}
