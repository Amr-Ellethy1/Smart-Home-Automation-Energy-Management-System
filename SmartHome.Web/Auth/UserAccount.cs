namespace SmartHomeSystem.Web.Auth;

public sealed class UserAccount
{
    public string Username { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public string Role { get; set; } = "Guest";
    public string? AssignedRoom { get; set; }
    public string PasswordHash { get; set; } = "";
    public string PasswordSalt { get; set; } = "";
}
