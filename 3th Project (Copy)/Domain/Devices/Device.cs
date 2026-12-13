using SmartHomeSystem.Domain;

namespace SmartHomeSystem.Domain.Devices;

public abstract class Device : IHomeComponent
{
    public int Id { get; set; }
    public string Name { get; set; }
    public bool IsOn { get; protected set; }
    public double PowerConsumption { get; set; }
    public bool IsConnected { get; set; } = true;
    public bool HasFault { get; set; }

    protected Device(string name, double powerConsumption)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Device name cannot be empty.", nameof(name));
        Name = name;
        PowerConsumption = powerConsumption;
    }

    public abstract void TurnOn();
    public abstract void TurnOff();

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"ID: {Id} | Name: {Name}");
        Console.WriteLine($"Status: {(IsOn ? "ON" : "OFF")} | Power: {PowerConsumption} W");
        Console.WriteLine($"Connection: {(IsConnected ? "Connected" : "Disconnected")} | Fault: {(HasFault ? "Yes" : "No")}");
    }
}
