namespace SmartHomeSystem.Monitoring;

public class ConsoleAlertObserver : IHomeObserver
{
    public void OnAlert(HomeAlert alert) => Console.WriteLine($"[{alert.Severity}] {alert.CreatedAt:T} - {alert.Message}");
}
