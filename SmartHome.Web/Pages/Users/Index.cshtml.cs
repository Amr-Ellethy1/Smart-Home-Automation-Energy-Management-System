using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartHomeSystem.Web.Auth;
using SmartHomeSystem.Web.Services;

namespace SmartHomeSystem.Web.Pages.Users;

public class IndexModel : PageModel
{
    private readonly UserAccountStore _users;
    private readonly SmartHomeDashboardService _home;
    public IndexModel(UserAccountStore users, SmartHomeDashboardService home) { _users = users; _home = home; }

    public IReadOnlyList<UserAccount> Users => _users.All;
    public IReadOnlyList<string> Rooms => _home.RoomNames;

    [BindProperty] public string DisplayName { get; set; } = "";
    [BindProperty] public string Username { get; set; } = "";
    [BindProperty] public string Password { get; set; } = "";
    [BindProperty] public string Role { get; set; } = "Member";
    [BindProperty] public string? AssignedRoom { get; set; }
    [TempData] public string? Message { get; set; }
    [TempData] public string? Error { get; set; }

    public void OnGet() { }

    public IActionResult OnPostAdd()
    {
        try
        {
            _users.Add(Username, Password, DisplayName, Role, AssignedRoom);
            Message = $"User '{Username.Trim()}' created successfully.";
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            Error = ex.Message;
        }
        return RedirectToPage();
    }

    public IActionResult OnPostUpdateRole(string targetUsername, string newRole, string? newRoom)
    {
        try
        {
            if (targetUsername.Equals(User.Identity?.Name, StringComparison.OrdinalIgnoreCase) && newRole != "Owner")
                throw new InvalidOperationException("You cannot change your own Owner role while signed in.");
            _users.UpdateRoleAndRoom(targetUsername, newRole, newRoom);
            Message = $"Updated '{targetUsername}' to {newRole}" + (newRole == "Guest" ? $" ({newRoom})." : ".");
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            Error = ex.Message;
        }
        return RedirectToPage();
    }

    public IActionResult OnPostDelete(string targetUsername)
    {
        try
        {
            if (targetUsername.Equals(User.Identity?.Name, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("You cannot delete the account currently signed in.");
            _users.Delete(targetUsername);
            Message = $"User '{targetUsername}' deleted.";
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            Error = ex.Message;
        }
        return RedirectToPage();
    }
}
