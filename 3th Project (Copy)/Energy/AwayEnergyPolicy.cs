using SmartHomeSystem.Domain.Devices;
namespace SmartHomeSystem.Energy;
public class AwayEnergyPolicy : IEnergyPolicy
{
    public string Name => "Away";
    public void Apply(IEnumerable<Device> devices)
    {
        foreach (var device in devices.Where(d => d is not SmartDoor and not TemperatureSensor)) device.TurnOff();
        foreach (var door in devices.OfType<SmartDoor>()) door.Lock();
        Console.WriteLine("Away energy policy applied.");
    }
}
