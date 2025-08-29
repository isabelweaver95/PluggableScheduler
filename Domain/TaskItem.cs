namespace PluggableScheduler.Domain;

public abstract class TaskItem
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Title { get; set; }
    public int Priority { get; private set; } = 3; // 1..5
    public DateTime? Due { get; private set; }
    public int EstimateMinutes { get; private set; } = 30;
    public List<string> Tags { get; } = new();
    public bool Completed { get; private set; } = false;

    protected TaskItem(string title, int priority = 3, DateTime? due = null, int estimateMinutes = 30, IEnumerable<string>? tags = null)
    {
        Title = title;
        SetPriority(priority);
        Due = due;
        EstimateMinutes = estimateMinutes;
        if (tags != null) Tags.AddRange(tags);
    }

    public void SetPriority(int priority)
    {
        //Set Priority to 1-5
        if (priority < 1 || priority > 5) throw new ArgumentOutOfRangeException(nameof(priority));
        Priority = priority;
    }

    public void SetDue(DateTime? due) => Due = due;
    public void MarkComplete() => Completed = true;
    public void MarkIncomplete() => Completed = false;

    public virtual double Urgency(DateTime now)
    {
        //calculate the urgancy
        double p = Priority;
        double timeWeight = Due.HasValue ? Math.Max((Due.Value - now).TotalHours, 0.1) : 72;
        return p * timeWeight;
    }

    public override string ToString()
    {
        //Make it a string to display
        var due = Due?.ToString("yyyy-MM-dd HH:mm") ?? "—";
        return $"[{(Completed ? "X" : " ")}] {Title} (P{Priority}, Est {EstimateMinutes}m, Due {due})";
    }
}
