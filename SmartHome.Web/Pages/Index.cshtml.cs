using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartHomeSystem.Domain.Devices;
using SmartHomeSystem.Web.Services;

namespace SmartHomeSystem.Web.Pages;

public class IndexModel : PageModel
{
    private readonly SmartHomeDashboardService _app;
    public IndexModel(SmartHomeDashboardService app) => _app = app;

    public SmartHomeDashboardService App => _app;
    public bool IsGuest => User.IsInRole("Guest");
    public string? AssignedRoom => User.FindFirst("AssignedRoom")?.Value;
    public IReadOnlyList<Device> GuestDevices => _app.GetDevicesForRoom(AssignedRoom);
    private bool CanManage => User.IsInRole("Owner") || User.IsInRole("Member");
    private IActionResult? RequireControl() => CanManage ? null : Forbid();

    [TempData] public string? Message { get; set; }
    [TempData] public string? Error { get; set; }

    [BindProperty(SupportsGet = true)] public string Tab { get; set; } = "overview";
    [BindProperty] public string ActiveTab { get; set; } = "overview";

    [BindProperty] public string DeviceType { get; set; } = "Light";
    [BindProperty] public string DeviceName { get; set; } = "";
    [BindProperty] public string? DeviceRoomPath { get; set; }
    [BindProperty] public int DeviceId { get; set; }
    [BindProperty] public int SettingValue { get; set; }

    [BindProperty] public string GroupName { get; set; } = "";
    [BindProperty] public string TargetGroupName { get; set; } = "";
    [BindProperty] public string ParentGroupName { get; set; } = "";
    [BindProperty] public string ChildGroupName { get; set; } = "";
    [BindProperty] public string GroupDeviceType { get; set; } = "Light";
    [BindProperty] public string GroupDeviceName { get; set; } = "";
    [BindProperty] public int ExistingGroupDeviceId { get; set; }

    [BindProperty] public string FloorName { get; set; } = "";
    [BindProperty] public string RoomName { get; set; } = "";
    [BindProperty] public int AssignDeviceId { get; set; }
    [BindProperty] public string SelectedRoomPath { get; set; } = "";

    [BindProperty] public double Threshold { get; set; } = 28;
    [BindProperty] public double Temperature { get; set; } = 24;
    [BindProperty] public string Policy { get; set; } = "Eco";
    [BindProperty] public string ScheduleTime { get; set; } = "22:00";

    public void OnGet()
    {
        if (string.IsNullOrWhiteSpace(Tab)) Tab = "overview";
    }

    private IActionResult RedirectWithFeedback(ActionFeedback feedback, string? fallbackTab = null)
    {
        if (feedback.IsError) Error = feedback.Message;
        else Message = feedback.Message;
        var targetTab = string.IsNullOrWhiteSpace(ActiveTab) ? (fallbackTab ?? "overview") : ActiveTab;
        return RedirectToPage(new { tab = targetTab });
    }

    public IActionResult OnPostLoadDemo()
    {
        if (RequireControl() is { } x) return x;
        return RedirectWithFeedback(_app.LoadDemoHome(), "overview");
    }

    public IActionResult OnPostAddDevice()
    {
        if (RequireControl() is { } x) return x;
        return RedirectWithFeedback(_app.AddDevice(DeviceType, DeviceName, DeviceRoomPath), "devices");
    }

    public IActionResult OnPostTurnOn()
    {
        var room = IsGuest ? AssignedRoom : null;
        if (IsGuest && !_app.IsDeviceInRoom(DeviceId, room)) return Forbid();
        return RedirectWithFeedback(_app.ToggleDevice(DeviceId, true, room), "devices");
    }

    public IActionResult OnPostTurnOff()
    {
        var room = IsGuest ? AssignedRoom : null;
        if (IsGuest && !_app.IsDeviceInRoom(DeviceId, room)) return Forbid();
        return RedirectWithFeedback(_app.ToggleDevice(DeviceId, false, room), "devices");
    }

    public IActionResult OnPostSetDeviceSetting()
    {
        var room = IsGuest ? AssignedRoom : null;
        if (IsGuest && !_app.IsDeviceInRoom(DeviceId, room)) return Forbid();
        return RedirectWithFeedback(_app.SetDeviceSetting(DeviceId, SettingValue, room), "devices");
    }

    public IActionResult OnPostToggleConnection()
    {
        if (RequireControl() is { } x) return x;
        return RedirectWithFeedback(_app.ToggleDeviceConnection(DeviceId), "devices");
    }

    public IActionResult OnPostToggleFault()
    {
        if (RequireControl() is { } x) return x;
        return RedirectWithFeedback(_app.ToggleDeviceFault(DeviceId), "devices");
    }

    public IActionResult OnPostRemoveDevice()
    {
        if (RequireControl() is { } x) return x;
        return RedirectWithFeedback(_app.RemoveDevice(DeviceId), "devices");
    }

    public IActionResult OnPostCreateGroup()
    {
        if (RequireControl() is { } x) return x;
        return RedirectWithFeedback(_app.CreateGroup(GroupName), "rooms");
    }

    public IActionResult OnPostAddToGroup()
    {
        if (RequireControl() is { } x) return x;
        return RedirectWithFeedback(_app.AddDeviceToGroup(TargetGroupName, GroupDeviceType, GroupDeviceName), "rooms");
    }

    public IActionResult OnPostAddExistingToGroup()
    {
        if (RequireControl() is { } x) return x;
        return RedirectWithFeedback(_app.AddExistingDeviceToGroup(TargetGroupName, ExistingGroupDeviceId), "rooms");
    }

    public IActionResult OnPostGroupOn()
    {
        if (RequireControl() is { } x) return x;
        return RedirectWithFeedback(_app.ToggleGroup(GroupName, true), "rooms");
    }

    public IActionResult OnPostGroupOff()
    {
        if (RequireControl() is { } x) return x;
        return RedirectWithFeedback(_app.ToggleGroup(GroupName, false), "rooms");
    }

    public IActionResult OnPostNestGroups()
    {
        if (RequireControl() is { } x) return x;
        return RedirectWithFeedback(_app.NestGroups(ParentGroupName, ChildGroupName), "rooms");
    }

    public IActionResult OnPostRemoveGroup()
    {
        if (RequireControl() is { } x) return x;
        return RedirectWithFeedback(_app.RemoveGroup(GroupName), "rooms");
    }

    public IActionResult OnPostRemoveRoom()
    {
        if (RequireControl() is { } x) return x;
        return RedirectWithFeedback(_app.RemoveRoom(FloorName, RoomName), "rooms");
    }

    public IActionResult OnPostRemoveFloor()
    {
        if (RequireControl() is { } x) return x;
        return RedirectWithFeedback(_app.RemoveFloor(FloorName), "rooms");
    }

    public IActionResult OnPostGoodNight()
    {
        if (RequireControl() is { } x) return x;
        return RedirectWithFeedback(_app.RunScene(false), "overview");
    }

    public IActionResult OnPostAway()
    {
        if (RequireControl() is { } x) return x;
        return RedirectWithFeedback(_app.RunScene(true), "overview");
    }

    public IActionResult OnPostCreateRoom()
    {
        if (RequireControl() is { } x) return x;
        return RedirectWithFeedback(_app.CreateFloorRoom(FloorName, RoomName), "rooms");
    }

    public IActionResult OnPostAssignRoom()
    {
        if (RequireControl() is { } x) return x;
        return RedirectWithFeedback(_app.AssignDeviceToRoomPath(AssignDeviceId, SelectedRoomPath), "rooms");
    }

    public IActionResult OnPostConfigureRule()
    {
        if (RequireControl() is { } x) return x;
        return RedirectWithFeedback(_app.ConfigureTemperatureRule(Threshold), "automation");
    }

    public IActionResult OnPostSimulateTemperature()
    {
        if (RequireControl() is { } x) return x;
        return RedirectWithFeedback(_app.SimulateTemperature(Temperature), "automation");
    }

    public IActionResult OnPostToggleRule()
    {
        if (RequireControl() is { } x) return x;
        return RedirectWithFeedback(_app.ToggleRule(), "automation");
    }

    public IActionResult OnPostApplyPolicy()
    {
        if (RequireControl() is { } x) return x;
        return RedirectWithFeedback(_app.ApplyPolicy(Policy), "automation");
    }

    public IActionResult OnPostConfigureSchedule()
    {
        if (RequireControl() is { } x) return x;
        if (TimeSpan.TryParse(ScheduleTime, out var time) && time >= TimeSpan.Zero && time < TimeSpan.FromDays(1))
            return RedirectWithFeedback(_app.ConfigureDailySchedule(time), "automation");

        Error = "Enter a valid time such as 22:00.";
        return RedirectToPage(new { tab = string.IsNullOrWhiteSpace(ActiveTab) ? "automation" : ActiveTab });
    }

    public IActionResult OnPostRunSchedule()
    {
        if (RequireControl() is { } x) return x;
        return RedirectWithFeedback(_app.RunDailySchedule(), "automation");
    }
}
