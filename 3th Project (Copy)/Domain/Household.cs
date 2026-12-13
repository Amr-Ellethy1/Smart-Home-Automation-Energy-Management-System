using SmartHomeSystem.Domain.Users;

namespace SmartHomeSystem.Domain;

public class Household
{
    private readonly List<HomeUser> _users = new();
    private readonly List<Floor> _floors = new();
    public string Name { get; }
    public IReadOnlyList<HomeUser> Users => _users.AsReadOnly();
    public IReadOnlyList<Floor> Floors => _floors.AsReadOnly();
    public Household(string name) { if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Household name is required."); Name = name.Trim(); }
    public void AddUser(HomeUser user) { if (_users.Any(u => u.Name.Equals(user.Name, StringComparison.OrdinalIgnoreCase))) throw new ArgumentException("User already exists."); _users.Add(user); }
    public Floor AddFloor(string name) { if (_floors.Any(f => f.Name.Equals(name, StringComparison.OrdinalIgnoreCase))) throw new ArgumentException("Floor already exists."); var floor = new Floor(name); _floors.Add(floor); return floor; }
    public void RegisterFloor(Floor floor) { if (_floors.Any(f => f.Name.Equals(floor.Name, StringComparison.OrdinalIgnoreCase))) return; _floors.Add(floor); }
    public HomeUser? FindUser(string name) => _users.FirstOrDefault(u => u.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    public Floor? FindFloor(string name) => _floors.FirstOrDefault(f => f.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    public void Display() { Console.WriteLine($"Household: {Name}"); Console.WriteLine("Users:"); foreach (var u in _users) Console.WriteLine($" - {u.Name}: {u.Role}"); foreach (var f in _floors) f.Display(); }
}
