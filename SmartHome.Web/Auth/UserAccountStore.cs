using System.Security.Cryptography;
using System.Text.Json;

namespace SmartHomeSystem.Web.Auth;

public sealed class UserAccountStore
{
    private readonly string _filePath;
    private readonly object _sync = new();
    private List<UserAccount> _users;
    private const int Iterations = 150_000;

    public UserAccountStore(IWebHostEnvironment env, IConfiguration config)
    {
        var folder = Path.Combine(env.ContentRootPath, "App_Data");
        Directory.CreateDirectory(folder);
        _filePath = Path.Combine(folder, "users.json");
        _users = File.Exists(_filePath)
            ? JsonSerializer.Deserialize<List<UserAccount>>(File.ReadAllText(_filePath)) ?? new()
            : new();
        if (_users.Count == 0)
        {
            var username = config["BootstrapOwner:Username"] ?? "owner";
            var password = config["BootstrapOwner:Password"] ?? "Owner@123";
            var display = config["BootstrapOwner:DisplayName"] ?? "Home Owner";
            _users.Add(Create(username, password, display, "Owner", null));
            Save();
        }
    }

    public IReadOnlyList<UserAccount> All { get { lock (_sync) return _users.Select(Clone).ToList(); } }
    public UserAccount? Find(string username) { lock (_sync) { var u = _users.FirstOrDefault(x => x.Username.Equals(username, StringComparison.OrdinalIgnoreCase)); return u is null ? null : Clone(u); } }

    public bool Verify(string username, string password, out UserAccount? account)
    {
        account = Find(username);
        if (account is null) return false;
        byte[] salt, expected;
        try { salt = Convert.FromBase64String(account.PasswordSalt); expected = Convert.FromBase64String(account.PasswordHash); }
        catch { return false; }
        var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, expected.Length);
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }

    public void Add(string username, string password, string displayName, string role, string? assignedRoom)
    {
        lock (_sync)
        {
            if (string.IsNullOrWhiteSpace(username) || username.Trim().Length < 3) throw new ArgumentException("Username must contain at least 3 characters.");
            if (string.IsNullOrWhiteSpace(password) || password.Length < 6) throw new ArgumentException("Password must contain at least 6 characters.");
            if (string.IsNullOrWhiteSpace(displayName)) throw new ArgumentException("Display name is required.");
            if (role is not ("Owner" or "Member" or "Guest")) throw new ArgumentException("Invalid role.");
            if (_users.Any(x => x.Username.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase))) throw new ArgumentException("Username already exists.");
            if (role == "Guest" && string.IsNullOrWhiteSpace(assignedRoom)) throw new ArgumentException("Choose one room for the Guest.");
            _users.Add(Create(username.Trim(), password, displayName.Trim(), role, role == "Guest" ? assignedRoom : null));
            Save();
        }
    }

    public void UpdateRoleAndRoom(string username, string role, string? assignedRoom)
    {
        lock (_sync)
        {
            var user = _users.FirstOrDefault(x => x.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
            if (user is null) throw new ArgumentException("User not found.");
            if (role is not ("Owner" or "Member" or "Guest")) throw new ArgumentException("Invalid role.");
            if (user.Role == "Owner" && role != "Owner" && _users.Count(x => x.Role == "Owner") <= 1)
                throw new InvalidOperationException("You cannot demote the last Owner account.");
            if (role == "Guest" && string.IsNullOrWhiteSpace(assignedRoom))
                throw new ArgumentException("Choose one room for the Guest.");
            user.Role = role;
            user.AssignedRoom = role == "Guest" ? assignedRoom : null;
            Save();
        }
    }

    public void Delete(string username)
    {
        lock (_sync)
        {
            var user = _users.FirstOrDefault(x => x.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
            if (user is null) throw new ArgumentException("User not found.");
            if (user.Role == "Owner" && _users.Count(x => x.Role == "Owner") <= 1) throw new InvalidOperationException("You cannot delete the last Owner account.");
            _users.Remove(user); Save();
        }
    }

    private static UserAccount Create(string username, string password, string display, string role, string? room)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
        return new UserAccount { Username=username, DisplayName=display, Role=role, AssignedRoom=room, PasswordSalt=Convert.ToBase64String(salt), PasswordHash=Convert.ToBase64String(hash) };
    }
    private void Save() => File.WriteAllText(_filePath, JsonSerializer.Serialize(_users, new JsonSerializerOptions { WriteIndented = true }));
    private static UserAccount Clone(UserAccount x) => new() { Username=x.Username, DisplayName=x.DisplayName, Role=x.Role, AssignedRoom=x.AssignedRoom, PasswordHash=x.PasswordHash, PasswordSalt=x.PasswordSalt };
}
