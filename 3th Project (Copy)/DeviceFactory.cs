using SmartHomeSystem.Domain.Devices;
using SmartHomeSystem.Adapters;

namespace SmartHomeSystem.Factories;

// Simple Factory: centralizes creation of supported device types.
public class DeviceFactory
{
    public Device CreateDevice(string type, string name) => type.Trim().ToLowerInvariant() switch
    {
        "light" => new SmartLight(name),
        "ac" => new SmartAC(name),
        "tv" => new SmartTV(name),
        "door" => new SmartDoor(name),
        "fan" => new FanAdapter(name),
        "plug" => new SmartPlug(name),
        "temperature" or "sensor" => new TemperatureSensor(name),
        _ => throw new ArgumentException("Invalid device type. Use Light, AC, TV, Door, Fan, Plug, or Temperature.")
    };
}
