using SmartHomeSystem.Domain.Devices;

namespace SmartHomeSystem.Domain;

public class Room
{
    private readonly List<Device> _devices = new();
    public string Name { get; }
    public IReadOnlyList<Device> Devices => _devices.AsReadOnly();
    public Room(string name) { if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Room name is required."); Name = name.Trim(); }
    public void AddDevice(Device device) { if (_devices.Any(d => d.Id == device.Id)) throw new ArgumentException("Device already belongs to this room."); _devices.Add(device); }
    public bool RemoveDevice(Device device) => _devices.RemoveAll(d => d.Id == device.Id) > 0;
    public void Display() { Console.WriteLine($"Room: {Name}"); foreach (var d in _devices) Console.WriteLine($" - {d.Name} ({d.GetType().Name})"); }
}
