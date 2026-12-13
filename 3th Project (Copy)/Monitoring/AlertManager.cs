namespace SmartHomeSystem.Monitoring;

public class AlertManager
{
    private readonly List<IHomeObserver> _observers = new();
    private readonly List<HomeAlert> _history = new();
    public IReadOnlyList<HomeAlert> History => _history.AsReadOnly();
    public void Subscribe(IHomeObserver observer) { if (!_observers.Contains(observer)) _observers.Add(observer); }
    public void Unsubscribe(IHomeObserver observer) => _observers.Remove(observer);
    public void Publish(string message, AlertSeverity severity)
    {
        var alert = new HomeAlert(message, severity, DateTime.Now); _history.Add(alert);
        foreach (var observer in _observers) observer.OnAlert(alert);
    }
    public void DisplayHistory() { if (_history.Count == 0) { Console.WriteLine("No alerts recorded."); return; } foreach (var alert in _history) Console.WriteLine($"[{alert.Severity}] {alert.CreatedAt:g} - {alert.Message}"); }
}
