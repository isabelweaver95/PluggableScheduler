namespace PluggableScheduler.Infrastructure;

using PluggableScheduler.Domain;

public interface ITaskRepository
{
    void SaveAll(IEnumerable<TaskItem> tasks);
    List<TaskItem> LoadAll();
}
