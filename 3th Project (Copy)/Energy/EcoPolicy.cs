using SmartHomeSystem.Domain.Devices;
namespace SmartHomeSystem.Energy;
public class EcoPolicy : IEnergyPolicy
{
    public string Name => "Eco";
    public void Apply(IEnumerable<Device> devices)
    {
        foreach (var device in devices.Where(d => d is SmartLight or SmartTV or SmartPlug or SmartHomeSystem.Adapters.FanAdapter)) device.TurnOff();
        foreach (var ac in devices.OfType<SmartAC>().Where(ac => ac.IsOn)) ac.SetTemperature(26);
        Console.WriteLine("Eco policy applied: non-essential devices were turned off and active AC units set to 26 C.");
    }
}
