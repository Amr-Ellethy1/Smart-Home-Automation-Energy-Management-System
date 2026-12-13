using SmartHomeSystem.Automation;
using SmartHomeSystem.Controllers;
using SmartHomeSystem.Domain;
using SmartHomeSystem.Domain.Devices;
using SmartHomeSystem.Domain.Users;
using SmartHomeSystem.Energy;
using SmartHomeSystem.Facades;
using SmartHomeSystem.Monitoring;

namespace SmartHomeSystem.Web.Services;

public sealed record ActionFeedback(bool IsError, string Message);

/// <summary>Thread-safe application-facing adapter between Razor Pages and the Smart Home domain.</summary>
public sealed class SmartHomeDashboardService
{
    private readonly object _sync = new();
    public HomeHubController Hub { get; } = HomeHubController.Instance;
    public HomeFacade Facade { get; }
    public Household Household { get; } = new("My Smart Home");
    public EnergyManager Energy { get; } = new();
    public AutomationRule? TemperatureRule { get; private set; }
    public DailySchedule? DailySchedule { get; private set; }

    public SmartHomeDashboardService()
    {
        Facade = new HomeFacade(Hub);
        Hub.Alerts.Subscribe(new WebAlertObserver());
    }

    public int DeviceCount { get { lock (_sync) return Hub.GetDevices().Count; } }
    public int ActiveDeviceCount { get { lock (_sync) return Hub.GetDevices().Count(d => d.IsOn); } }
    public int ConnectedDeviceCount { get { lock (_sync) return Hub.GetDevices().Count(d => d.IsConnected); } }
    public double CurrentWatts { get { lock (_sync) return Energy.GetCurrentEstimatedWatts(Hub.GetDevices()); } }
    public IReadOnlyList<Device> Devices { get { lock (_sync) return Hub.GetDevices().ToList(); } }
    public IReadOnlyList<DeviceGroup> Groups { get { lock (_sync) return Hub.GetGroups().ToList(); } }
    public IReadOnlyList<Floor> Floors { get { lock (_sync) return Hub.GetFloors().ToList(); } }
    public IReadOnlyList<HomeAlert> Alerts { get { lock (_sync) return Hub.Alerts.History.ToList(); } }
    public IReadOnlyList<HomeUser> Users { get { lock (_sync) return Household.Users.ToList(); } }
    public IReadOnlyList<string> RoomNames
    {
        get { lock (_sync) return Hub.GetFloors().SelectMany(f => f.Rooms.Select(r => $"{f.Name} / {r.Name}")).ToList(); }
    }

    public string? GetDeviceRoomPath(int deviceId)
    {
        lock (_sync)
        {
            foreach (var floor in Hub.GetFloors())
                foreach (var room in floor.Rooms)
                    if (room.Devices.Any(d => d.Id == deviceId))
                        return $"{floor.Name} / {room.Name}";
            return null;
        }
    }

    public IReadOnlyList<Device> GetDevicesForRoom(string? roomPath)
    {
        lock (_sync)
        {
            if (string.IsNullOrWhiteSpace(roomPath)) return Array.Empty<Device>();
            var parts = roomPath.Split(" / ", 2, StringSplitOptions.TrimEntries);
            if (parts.Length != 2) return Array.Empty<Device>();
            var room = Hub.FindFloor(parts[0])?.FindRoom(parts[1]);
            return room?.Devices.ToList() ?? new List<Device>();
        }
    }

    public bool IsDeviceInRoom(int deviceId, string? roomPath) => GetDevicesForRoom(roomPath).Any(d => d.Id == deviceId);

    public ActionFeedback AddDevice(string type, string name, string? roomPath = null) => Run(() =>
    {
        var device = Hub.AddDevice(type, name);
        if (!string.IsNullOrWhiteSpace(roomPath))
        {
            var parts = roomPath.Split(" / ", 2, StringSplitOptions.TrimEntries);
            if (parts.Length == 2) Hub.AddDeviceToRoom(device.Id, parts[0], parts[1]);
        }
        return $"Device '{device.Name}' added (#{device.Id}).";
    });

    public ActionFeedback ToggleDevice(int id, bool turnOn, string? guestRoom = null) => Run(() =>
    {
        if (guestRoom is not null && !IsDeviceInRoom(id, guestRoom))
            throw new InvalidOperationException("Guests can control devices only in their assigned room.");
        var device = Hub.FindDevice(id) ?? throw new ArgumentException("Device not found.");
        if (!device.IsConnected) throw new InvalidOperationException("This device is offline/disconnected.");
        if (device.HasFault) throw new InvalidOperationException("This device has a fault and cannot be controlled.");
        if (turnOn) device.TurnOn(); else device.TurnOff();
        var stateText = device is SmartDoor door ? (door.IsLocked ? "locked" : "unlocked") : (turnOn ? "turned on" : "turned off");
        return $"{device.Name} {stateText}.";
    });

    public ActionFeedback SetDeviceSetting(int id, int value, string? guestRoom = null) => Run(() =>
    {
        if (guestRoom is not null && !IsDeviceInRoom(id, guestRoom))
            throw new InvalidOperationException("Guests can control devices only in their assigned room.");
        var device = Hub.FindDevice(id) ?? throw new ArgumentException("Device not found.");
        if (!device.IsConnected) throw new InvalidOperationException("This device is offline/disconnected.");
        if (device.HasFault) throw new InvalidOperationException("This device has a fault and cannot be controlled.");

        switch (device)
        {
            case SmartLight light:
                light.SetBrightness(value);
                return $"{light.Name} brightness set to {light.Brightness}%.";
            case SmartAC ac:
                int clamped = Math.Clamp(value, 16, 30);
                ac.SetTemperature(clamped);
                return $"{ac.Name} target temperature set to {ac.Temperature}°C.";
            case SmartTV tv:
                tv.Volume = Math.Clamp(value, 0, 100);
                return $"{tv.Name} volume set to {tv.Volume}%.";
            default:
                throw new InvalidOperationException("This device type does not support adjustable levels.");
        }
    });

    public ActionFeedback ToggleDeviceConnection(int id) => Run(() =>
    {
        var device = Hub.FindDevice(id) ?? throw new ArgumentException("Device not found.");
        device.IsConnected = !device.IsConnected;
        return $"{device.Name} is now {(device.IsConnected ? "connected" : "offline")}.";
    });

    public ActionFeedback ToggleDeviceFault(int id) => Run(() =>
    {
        var device = Hub.FindDevice(id) ?? throw new ArgumentException("Device not found.");
        device.HasFault = !device.HasFault;
        if (device.HasFault)
            Hub.Alerts.Publish($"Fault simulated on {device.Name} (#{device.Id}).", AlertSeverity.Critical);
        return device.HasFault ? $"Fault triggered on {device.Name}." : $"Fault cleared on {device.Name}.";
    });

    public ActionFeedback RemoveDevice(int id) => Run(() =>
    {
        Hub.RemoveDevice(id);
        return "Device removed.";
    });

    public ActionFeedback CreateGroup(string name) => Run(() =>
    {
        Hub.CreateGroup(name);
        return $"Group '{name.Trim()}' created.";
    });

    public ActionFeedback AddDeviceToGroup(string group, string type, string name) => Run(() =>
    {
        var device = Hub.AddDeviceToGroup(group, type, name);
        return $"'{device.Name}' added to group '{group}'.";
    });

    public ActionFeedback AddExistingDeviceToGroup(string group, int deviceId) => Run(() =>
    {
        Hub.AddExistingDeviceToGroup(group, deviceId);
        var d = Hub.FindDevice(deviceId);
        return $"'{d?.Name}' added to group '{group}'.";
    });

    public ActionFeedback ToggleGroup(string name, bool turnOn) => Run(() =>
    {
        if (turnOn) Hub.TurnOnGroup(name); else Hub.TurnOffGroup(name);
        return $"Group '{name}' turned {(turnOn ? "on" : "off")}.";
    });

    public ActionFeedback NestGroups(string parent, string child) => Run(() =>
    {
        Hub.AddGroupToGroup(parent, child);
        return $"Group '{child}' nested inside '{parent}'.";
    });

    public ActionFeedback RemoveGroup(string name) => Run(() =>
    {
        Hub.RemoveGroup(name);
        return $"Group '{name}' deleted.";
    });

    public ActionFeedback RemoveRoom(string floorName, string roomName) => Run(() =>
    {
        Hub.RemoveRoom(floorName, roomName);
        return $"Room '{roomName}' deleted from '{floorName}'.";
    });

    public ActionFeedback RemoveFloor(string floorName) => Run(() =>
    {
        Hub.RemoveFloor(floorName);
        return $"Floor '{floorName}' and its rooms deleted.";
    });

    public ActionFeedback RunScene(bool away) => Run(() =>
    {
        if (away) Facade.LeaveHome(); else Facade.GoodNight();
        return $"{(away ? "Away Mode" : "Good Night")} scene executed.";
    });

    public ActionFeedback CreateFloorRoom(string floorName, string roomName) => Run(() =>
    {
        var floor = Hub.FindFloor(floorName);
        if (floor == null) { floor = Hub.CreateFloor(floorName); Household.RegisterFloor(floor); }
        floor.AddRoom(roomName);
        return $"Room '{roomName.Trim()}' created on '{floor.Name}'.";
    });

    public ActionFeedback AssignDeviceToRoomPath(int id, string roomPath) => Run(() =>
    {
        var parts = roomPath.Split(" / ", 2, StringSplitOptions.TrimEntries);
        if (parts.Length != 2) throw new ArgumentException("Select a valid floor and room.");
        Hub.AddDeviceToRoom(id, parts[0], parts[1]);
        return $"Device assigned to {roomPath}.";
    });

    public ActionFeedback ConfigureTemperatureRule(double threshold) => Run(() =>
    {
        _ = Hub.GetDevices().OfType<TemperatureSensor>().FirstOrDefault() ?? throw new InvalidOperationException("Add a Temperature Sensor first.");
        var ac = Hub.GetDevices().OfType<SmartAC>().FirstOrDefault() ?? throw new InvalidOperationException("Add a Smart AC first.");
        TemperatureRule = new AutomationRule("High Temperature → AC On", threshold, ac, Hub.Alerts);
        return $"Rule configured: temperature ≥ {threshold:F1}°C turns on {ac.Name}.";
    });

    public ActionFeedback SimulateTemperature(double value) => Run(() =>
    {
        var sensor = Hub.GetDevices().OfType<TemperatureSensor>().FirstOrDefault() ?? throw new InvalidOperationException("Add a Temperature Sensor first.");
        sensor.SetSimulatedTemperature(value);
        if (value >= 35) Hub.Alerts.Publish($"Critical temperature reading: {value:F1}°C.", AlertSeverity.Critical);
        if (TemperatureRule == null) return $"Sensor reading updated to {value:F1}°C. No rule is configured yet.";
        TemperatureRule.Evaluate(value);
        return $"Sensor reading: {value:F1}°C. Automation evaluated.";
    });

    public ActionFeedback ToggleRule() => Run(() =>
    {
        if (TemperatureRule == null) throw new InvalidOperationException("Configure a temperature rule first.");
        TemperatureRule.IsEnabled = !TemperatureRule.IsEnabled;
        return $"Automation rule {(TemperatureRule.IsEnabled ? "enabled" : "disabled")}.";
    });

    public ActionFeedback ApplyPolicy(string policyName) => Run(() =>
    {
        IEnergyPolicy policy = policyName.Trim().ToLowerInvariant() switch
        {
            "comfort" => new ComfortPolicy(),
            "eco" => new EcoPolicy(),
            "away" => new AwayEnergyPolicy(),
            _ => throw new ArgumentException("Choose Comfort, Eco, or Away.")
        };
        Energy.ApplyPolicy(policy, Hub.GetDevices());
        return $"{policy.Name} energy policy applied.";
    });

    public ActionFeedback ConfigureDailySchedule(TimeSpan time) => Run(() =>
    {
        DailySchedule = new DailySchedule("Daily Away Mode", time, Facade.LeaveHome);
        return $"Daily Away Mode scheduled for {time:hh\\:mm}.";
    });

    public ActionFeedback RunDailySchedule() => Run(() =>
    {
        if (DailySchedule == null) throw new InvalidOperationException("Configure a schedule first.");
        return DailySchedule.CheckAndRun(DateTime.Now)
            ? "Scheduled Away Mode executed."
            : "Schedule is not due yet or has already run today.";
    });

    public ActionFeedback LoadDemoHome() => Run(() =>
    {
        if (Hub.GetDevices().Count > 0 || Hub.GetFloors().Count > 0)
            throw new InvalidOperationException("Demo data can only be loaded into an empty home.");

        var ground = Hub.CreateFloor("Ground Floor"); Household.RegisterFloor(ground);
        var upper = Hub.CreateFloor("Upper Floor"); Household.RegisterFloor(upper);
        ground.AddRoom("Living Room");
        ground.AddRoom("Kitchen");
        upper.AddRoom("Master Bedroom");

        var light = Hub.AddDevice("Light", "Living Room Ceiling");
        var ac = Hub.AddDevice("AC", "Living Room AC");
        var tv = Hub.AddDevice("TV", "Main Smart TV");
        var door = Hub.AddDevice("Door", "Front Entrance");
        var sensor = Hub.AddDevice("Temperature", "Hallway Sensor");
        var bedLight = Hub.AddDevice("Light", "Bedroom Lamp");

        Hub.AddDeviceToRoom(light.Id, "Ground Floor", "Living Room");
        Hub.AddDeviceToRoom(ac.Id, "Ground Floor", "Living Room");
        Hub.AddDeviceToRoom(tv.Id, "Ground Floor", "Living Room");
        Hub.AddDeviceToRoom(door.Id, "Ground Floor", "Living Room");
        Hub.AddDeviceToRoom(sensor.Id, "Ground Floor", "Kitchen");
        Hub.AddDeviceToRoom(bedLight.Id, "Upper Floor", "Master Bedroom");

        Hub.CreateGroup("Living Room");
        Hub.AddExistingDeviceToGroup("Living Room", light.Id);
        Hub.AddExistingDeviceToGroup("Living Room", ac.Id);
        Hub.AddExistingDeviceToGroup("Living Room", tv.Id);

        light.TurnOn();
        return "Sample Smart Home loaded (2 floors, 3 rooms, 6 devices, 1 group).";
    });

    private ActionFeedback Run(Func<string> action)
    {
        lock (_sync)
        {
            try { return new ActionFeedback(false, action()); }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException) { return new ActionFeedback(true, ex.Message); }
        }
    }

    private sealed class WebAlertObserver : IHomeObserver
    {
        public void OnAlert(HomeAlert alert) { /* AlertManager retains history for the dashboard. */ }
    }
}
