namespace SmartHomeSystem.Domain.Devices;

public class TemperatureSensor : Device
{
    public double TemperatureCelsius { get; private set; } = 24;
    public TemperatureSensor(string name) : base(name, 1) { }
    public double ReadTemperature() => TemperatureCelsius;
    public void SetSimulatedTemperature(double value)
    {
        if (value < -50 || value > 100) throw new ArgumentOutOfRangeException(nameof(value));
        TemperatureCelsius = value;
        Console.WriteLine($"{Name} reading: {TemperatureCelsius:F1} C");
    }
    public override void TurnOn() { IsOn = true; Console.WriteLine($"{Name} Sensor is active"); }
    public override void TurnOff() { IsOn = false; Console.WriteLine($"{Name} Sensor is inactive"); }
    public override void DisplayInfo() { base.DisplayInfo(); Console.WriteLine($"Temperature: {TemperatureCelsius:F1} C"); }
}
