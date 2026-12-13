namespace SmartHomeSystem.Monitoring;

public enum AlertSeverity { Info, Warning, Critical }
public record HomeAlert(string Message, AlertSeverity Severity, DateTime CreatedAt);
