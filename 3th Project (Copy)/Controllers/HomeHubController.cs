using SmartHomeSystem.Domain;
using SmartHomeSystem.Domain.Devices;
using SmartHomeSystem.Factories;
using SmartHomeSystem.Monitoring;

namespace SmartHomeSystem.Controllers;

public sealed class HomeHubController
{
    private static readonly HomeHubController _instance = new();
    private readonly List<DeviceGroup> _groups = new();
    private readonly List<Device> _devices = new();
    private readonly List<Floor> _floors = new();
    private readonly DeviceFactory _factory = new();
    private int _nextId = 1;
    private HomeHubController() { }
    public static HomeHubController Instance => _instance;
    public AlertManager Alerts { get; } = new();

    public Device AddDevice(string type, string name)
    {
        Device device = _factory.CreateDevice(type, name); device.Id = _nextId++; _devices.Add(device); return device;
    }
    public IReadOnlyList<Device> GetDevices() => _devices.AsReadOnly();
    public Device? FindDevice(int id) => _devices.Find(d => d.Id == id);
    public IReadOnlyList<DeviceGroup> GetGroups() => _groups.AsReadOnly();
    public DeviceGroup? FindGroup(string name) => _groups.FirstOrDefault(g => g.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    public void AddGroup(DeviceGroup group)
    {
        if (FindGroup(group.Name) != null) throw new ArgumentException("Group already exists.");
        _groups.Add(group);
    }
    public DeviceGroup CreateGroup(string groupName) { if (string.IsNullOrWhiteSpace(groupName)) throw new ArgumentException("Group name is required."); var group = new DeviceGroup(groupName); AddGroup(group); return group; }
    public Device AddDeviceToGroup(string groupName, string deviceType, string deviceName)
    {
        var group = FindGroup(groupName) ?? CreateGroup(groupName); var device = AddDevice(deviceType, deviceName);
        try { group.AddComponent(device); } catch { _devices.Remove(device); throw; } return device;
    }
    public void AddExistingDeviceToGroup(string groupName, int deviceId)
    {
        var group = FindGroup(groupName) ?? throw new ArgumentException("Group not found.");
        var device = FindDevice(deviceId) ?? throw new ArgumentException("Device not found.");
        group.AddComponent(device);
    }
    public void AddGroupToGroup(string parentGroupName, string childGroupName)
    {
        var parent = FindGroup(parentGroupName); var child = FindGroup(childGroupName);
        if (parent == null || child == null) throw new ArgumentException("Group not found.");
        if (parent == child || child.ContainsGroup(parent)) throw new ArgumentException("Circular reference detected.");
        parent.AddComponent(child);
    }
    public void RemoveDevice(int deviceId)
    {
        var device = FindDevice(deviceId); if (device == null) throw new ArgumentException("Device not found.");
        foreach (var group in _groups) group.RemoveDevice(device);
        foreach (var floor in _floors)
            foreach (var room in floor.Rooms)
                room.RemoveDevice(device);
        _devices.Remove(device);
    }
    public void TurnOnGroup(string groupName) { var group = FindGroup(groupName) ?? throw new ArgumentException("Group not found."); group.TurnOn(); }
    public void TurnOffGroup(string groupName) { var group = FindGroup(groupName) ?? throw new ArgumentException("Group not found."); group.TurnOff(); }
    public void RemoveGroup(string groupName)
    {
        var group = FindGroup(groupName) ?? throw new ArgumentException("Group not found.");
        foreach (var parent in _groups) parent.RemoveComponent(group);
        _groups.Remove(group);
    }
    public void RemoveRoom(string floorName, string roomName)
    {
        var floor = FindFloor(floorName) ?? throw new ArgumentException("Floor not found.");
        if (!floor.RemoveRoom(roomName)) throw new ArgumentException("Room not found.");
    }
    public void RemoveFloor(string floorName)
    {
        var floor = FindFloor(floorName) ?? throw new ArgumentException("Floor not found.");
        _floors.Remove(floor);
    }
    public Floor CreateFloor(string name)
    {
        if (_floors.Any(f => f.Name.Equals(name, StringComparison.OrdinalIgnoreCase))) throw new ArgumentException("Floor already exists.");
        var floor = new Floor(name); _floors.Add(floor); return floor;
    }
    public IReadOnlyList<Floor> GetFloors() => _floors.AsReadOnly();
    public Floor? FindFloor(string name) => _floors.FirstOrDefault(f => f.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    public Room CreateRoom(string floorName, string roomName)
    {
        var floor = FindFloor(floorName) ?? throw new ArgumentException("Floor not found."); return floor.AddRoom(roomName);
    }
    public void AddDeviceToRoom(int deviceId, string floorName, string roomName)
    {
        var device = FindDevice(deviceId) ?? throw new ArgumentException("Device not found.");
        var floor = FindFloor(floorName) ?? throw new ArgumentException("Floor not found.");
        var room = floor.FindRoom(roomName) ?? throw new ArgumentException("Room not found.");
        foreach (var f in _floors)
            foreach (var r in f.Rooms)
                if (r != room) r.RemoveDevice(device);
        room.AddDevice(device);
    }
    public void DisplayFloors() { if (_floors.Count == 0) Console.WriteLine("No floors created."); foreach (var floor in _floors) floor.Display(); }
}
