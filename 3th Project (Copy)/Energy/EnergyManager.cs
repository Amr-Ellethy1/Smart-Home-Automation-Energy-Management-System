using SmartHomeSystem.Domain.Devices;
namespace SmartHomeSystem.Energy;

public class EnergyManager
{
    public double GetCurrentEstimatedWatts(IEnumerable<Device> devices) => devices.Where(d => d.IsOn && d is not SmartDoor).Sum(d => d.PowerConsumption);
    public void ApplyPolicy(IEnergyPolicy policy, IEnumerable<Device> devices) { Console.WriteLine($"Applying {policy.Name} policy..."); policy.Apply(devices); }
    public void DisplayReport(IEnumerable<Device> devices)
    {
        var list = devices.ToList(); double watts = GetCurrentEstimatedWatts(list);
        Console.WriteLine("\n===== ENERGY REPORT =====");
        Console.WriteLine($"Currently active estimated load: {watts:F1} W");
        Console.WriteLine($"Estimated energy if maintained for 1 hour: {watts / 1000:F3} kWh");
        Console.WriteLine("Note: this is a simulated estimate based on each device's configured wattage.");
    }
}
