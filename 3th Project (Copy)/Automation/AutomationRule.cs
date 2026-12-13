using SmartHomeSystem.Domain.Devices;
using SmartHomeSystem.Monitoring;

namespace SmartHomeSystem.Automation;

public class AutomationRule
{
    public string Name { get; }
    public bool IsEnabled { get; set; } = true;
    public double TemperatureThreshold { get; }
    private readonly SmartAC _targetAc;
    private readonly AlertManager _alerts;
    public List<string> ExecutionHistory { get; } = new();
    public AutomationRule(string name, double threshold, SmartAC targetAc, AlertManager alerts)
    { Name = name; TemperatureThreshold = threshold; _targetAc = targetAc; _alerts = alerts; }
    public void Evaluate(double temperature)
    {
        if (!IsEnabled) { Console.WriteLine($"Rule '{Name}' is disabled."); return; }
        if (temperature >= TemperatureThreshold)
        {
            _targetAc.TurnOn();
            string entry = $"{DateTime.Now:g}: {Name} triggered at {temperature:F1} C; AC turned on.";
            ExecutionHistory.Add(entry); Console.WriteLine(entry);
            _alerts.Publish($"Automation '{Name}' activated the AC because temperature reached {temperature:F1} C.", AlertSeverity.Warning);
        }
        else Console.WriteLine($"Rule '{Name}': condition not met.");
    }
}
