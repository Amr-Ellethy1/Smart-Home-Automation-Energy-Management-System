using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartHomeSystem.Web.Auth;
namespace SmartHomeSystem.Web.Pages.Account;
public class LoginModel : PageModel
{
    private readonly UserAccountStore _users;
    public LoginModel(UserAccountStore users) => _users = users;
    [BindProperty] public string Username { get; set; } = "";
    [BindProperty] public string Password { get; set; } = "";
    [TempData] public string? ErrorMessage { get; set; }
    public void OnGet() { }
    public async Task<IActionResult> OnPostAsync()
    {
        if (!_users.Verify(Username, Password, out var user) || user is null) { ErrorMessage = "Invalid username or password."; return RedirectToPage(); }
        var claims = new List<Claim> { new(ClaimTypes.Name, user.Username), new(ClaimTypes.GivenName, user.DisplayName), new(ClaimTypes.Role, user.Role) };
        if (!string.IsNullOrWhiteSpace(user.AssignedRoom)) claims.Add(new Claim("AssignedRoom", user.AssignedRoom));
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        return RedirectToPage("/Index");
    }
}
