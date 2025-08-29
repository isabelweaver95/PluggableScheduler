namespace PluggableScheduler.Domain;

public sealed class RecurringRule
{
    public string Frequency { get; init; } = "weekly"; // daily/weekly/monthly
    public int Interval { get; init; } = 1;

    public RecurringRule() { }
    public RecurringRule(string frequency, int interval)
    {
        Frequency = frequency;
        Interval  = interval;
    }

    public DateTime NextDue(DateTime lastDue) => Frequency switch
    {
        //TODO: Add support for yearly
        "daily"   => lastDue.AddDays(Interval),
        "weekly"  => lastDue.AddDays(7 * Interval),
        "monthly" => lastDue.AddMonths(Interval),
        _ => throw new ArgumentException("Unknown frequency")
    };
}
