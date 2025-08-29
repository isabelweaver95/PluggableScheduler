namespace PluggableScheduler.Demo;

using PluggableScheduler.Infrastructure;
using PluggableScheduler.Patterns.Events;
using PluggableScheduler.Strategies;
using PluggableScheduler.Application;
using PluggableScheduler.Domain;
using PluggableScheduler.Patterns.Commands;

public static class DemoRunner
{
    public static void Run()
    {
        Console.WriteLine("Pluggable Task Scheduler");
        var repo = new JsonTaskRepository();
        var bus  = new EventBus();
        bus.Subscribe(new ConsoleNotifier());
        var scheduler = new Scheduler(repo, bus, new EarliestDeadlineFirst());
        var commands  = new CommandManager();

        if (!scheduler.All().Any())
        {
            //adding a tasks that is recurring
            scheduler.Add(new RecurringTask(
                "Weekly long run",
                new RecurringRule("weekly", 1),
                priority: 2,
                due: DateTime.Today.AddDays(1).AddHours(9),
                estimateMinutes: 90,
                tags: new[] { "fitness" }));

            scheduler.Add(new RecurringTask(
                "Team standup",
                new RecurringRule("daily", 1),
                priority: 1,
                due: DateTime.Today.AddHours(9),
                estimateMinutes: 15,
                tags: new[] { "work" }));

            scheduler.Add(new OneOff("Finish resume bullet points", 2, DateTime.Today.AddHours(14), 50, new[] { "career" }));
            scheduler.Add(new OneOff("Grocery run", 4, null, 25, new[] { "errand" }));
            scheduler.Save();
        }

        //Displaying tasks
        Console.WriteLine("\nStrategy: EarliestDeadlineFirst");
        Print(scheduler.PlanToday(DateTime.Now));

        scheduler.SetStrategy(new PriorityFirst());
        Console.WriteLine("\n Strategy: PriorityFirst");
        Print(scheduler.PlanToday(DateTime.Now));

        scheduler.SetStrategy(new PomodoroStyle());
        Console.WriteLine("\nStrategy: PomodoroStyle");
        var today = scheduler.PlanToday(DateTime.Now).ToList();
        Print(today);

        var first = today.FirstOrDefault();
        if (first is not null)
        {
            Console.WriteLine($"\nCompleting: {first.Title}");
            scheduler.Complete(first, commands);
            scheduler.Save();
            Console.WriteLine("After completion:");
            Print(scheduler.PlanToday(DateTime.Now));

            Console.WriteLine("\nUndo last action...");
            commands.UndoLast();
            scheduler.Save();
            Print(scheduler.PlanToday(DateTime.Now));
        }

        Console.WriteLine("\nDone. Repo: tasks.json");
    }

    private static void Print(IEnumerable<TaskItem> tasks)
    {
        int i = 1;
        foreach (var t in tasks.Take(8))
            Console.WriteLine($"{i++}. {t}");
    }

    // Simple concrete non-recurring task leaf
    private sealed class OneOff : TaskItem
    {
        public OneOff(string title, int priority, DateTime? due, int estimateMinutes, IEnumerable<string>? tags)
            : base(title, priority, due, estimateMinutes, tags) { }
    }
}
