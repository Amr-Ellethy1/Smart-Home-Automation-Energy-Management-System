namespace SmartHomeSystem.Domain.Users;

public enum UserRole { Owner, Member, Guest }

public class HomeUser
{
    public string Name { get; }
    public UserRole Role { get; }
    public HomeUser(string name, UserRole role) { if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("User name is required."); Name = name.Trim(); Role = role; }
    public bool CanManageHome => Role == UserRole.Owner;
    public bool CanControlDevices => Role is UserRole.Owner or UserRole.Member;
}
