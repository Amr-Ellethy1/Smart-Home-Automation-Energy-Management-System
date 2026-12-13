namespace SmartHomeSystem.Automation;

// A recurring daily schedule. The application checks it when the user selects the schedule-check menu item.
public class DailySchedule
{
    public string Name { get; }
    public TimeSpan RunAt { get; }
    public bool IsEnabled { get; set; } = true;
    public DateOnly? LastRunDate { get; private set; }
    public List<string> ExecutionHistory { get; } = new();
    private readonly Action _action;

    public DailySchedule(string name, TimeSpan runAt, Action action)
    {
        if (runAt < TimeSpan.Zero || runAt >= TimeSpan.FromDays(1)) throw new ArgumentOutOfRangeException(nameof(runAt));
        Name = name; RunAt = runAt; _action = action;
    }

    public bool CheckAndRun(DateTime now)
    {
        if (!IsEnabled || now.TimeOfDay < RunAt || LastRunDate == DateOnly.FromDateTime(now)) return false;
        _action();
        LastRunDate = DateOnly.FromDateTime(now);
        ExecutionHistory.Add($"{now:g}: Schedule '{Name}' executed.");
        return true;
    }
}
