using SmartHomeSystem.Domain.Devices;
namespace SmartHomeSystem.Domain;

public class DeviceGroup : IHomeComponent
{
    public string Name { get; }
    private readonly List<IHomeComponent> _components = new();
    public IReadOnlyList<IHomeComponent> Components => _components.AsReadOnly();
    public DeviceGroup(string name) { if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Group name is required."); Name = name.Trim(); }
    public void AddComponent(IHomeComponent component)
    {
        if (component == this) throw new ArgumentException("A group cannot contain itself.");
        if (_components.Contains(component)) throw new ArgumentException("Component already exists in this group.");
        if (component is DeviceGroup group && group.ContainsGroup(this)) throw new ArgumentException("Circular reference detected.");
        _components.Add(component);
    }
    public void RemoveComponent(IHomeComponent component) => _components.Remove(component);
    public bool ContainsGroup(DeviceGroup target)
    {
        var visited = new HashSet<DeviceGroup>(); return ContainsGroup(target, visited);
    }
    private bool ContainsGroup(DeviceGroup target, HashSet<DeviceGroup> visited)
    {
        if (!visited.Add(this)) return false;
        foreach (var component in _components)
            if (component == target || (component is DeviceGroup group && group.ContainsGroup(target, visited))) return true;
        return false;
    }
    public void TurnOn() { foreach (var component in _components) component.TurnOn(); }
    public void TurnOff() { Console.WriteLine($"Turning OFF Group: {Name}"); foreach (var component in _components) component.TurnOff(); }
    public bool RemoveDevice(Device device)
    {
        bool removed = false;
        for (int i = _components.Count - 1; i >= 0; i--)
        {
            var component = _components[i];
            if (component is Device current && current.Id == device.Id) { _components.RemoveAt(i); removed = true; }
            else if (component is DeviceGroup group && group.RemoveDevice(device)) { removed = true; }
        }
        return removed;
    }
    public void DisplayInfo()
    {
        Console.WriteLine($"\n===== Group: {Name} =====");
        if (_components.Count == 0) { Console.WriteLine("(Empty group)"); return; }
        foreach (var component in _components) component.DisplayInfo();
    }
}
