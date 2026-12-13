namespace SmartHomeSystem.Domain;

public class Floor
{
    private readonly List<Room> _rooms = new();
    public string Name { get; }
    public IReadOnlyList<Room> Rooms => _rooms.AsReadOnly();
    public Floor(string name) { if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Floor name is required."); Name = name.Trim(); }
    public Room AddRoom(string name)
    {
        if (_rooms.Any(r => r.Name.Equals(name, StringComparison.OrdinalIgnoreCase))) throw new ArgumentException("Room already exists on this floor.");
        var room = new Room(name); _rooms.Add(room); return room;
    }
    public Room? FindRoom(string name) => _rooms.FirstOrDefault(r => r.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    public bool RemoveRoom(string name)
    {
        var room = FindRoom(name);
        return room is not null && _rooms.Remove(room);
    }
    public void Display() { Console.WriteLine($"\nFloor: {Name}"); foreach (var room in _rooms) room.Display(); }
}
