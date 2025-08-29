namespace PluggableScheduler.Domain;

public sealed class RecurringTask : TaskItem
{
    public RecurringRule Rule { get; init; }

    public RecurringTask(string title, RecurringRule rule, int priority = 3, DateTime? due = null, int estimateMinutes = 30, IEnumerable<string>? tags = null)
        : base(title, priority, due, estimateMinutes, tags)
    {
        //Needed for deserialization
        Rule = rule;
    }

    public RecurringTask SpawnNext()
    {
        //Check that a due date is set
        if (Due is null) throw new InvalidOperationException("RecurringTask requires a due date to spawn next.");
        return new RecurringTask(Title, Rule, Priority, Rule.NextDue(Due.Value), EstimateMinutes, Tags);
    }
}
