using SmartHomeSystem.Adapters;
using SmartHomeSystem.Automation;
using SmartHomeSystem.Controllers;
using SmartHomeSystem.Domain;
using SmartHomeSystem.Domain.Devices;
using SmartHomeSystem.Domain.Users;
using SmartHomeSystem.Energy;
using SmartHomeSystem.Facades;
using SmartHomeSystem.Monitoring;

namespace SmartHomeSystem;

internal class Program
{
    private static readonly HomeHubController Hub = HomeHubController.Instance;
    private static readonly HomeFacade Facade = new(Hub);
    private static readonly Household Household = new("My Smart Home");
    private static readonly EnergyManager Energy = new();
    private static readonly ConsoleAlertObserver AlertObserver = new();
    private static AutomationRule? _temperatureRule;
    private static SmartHomeSystem.Automation.DailySchedule? _dailySchedule;

    private static void Main()
    {
        Hub.Alerts.Subscribe(AlertObserver);
        bool running = true;
        while (running)
        {
            PrintMenu();
            Console.Write("Choose: ");
            switch (Console.ReadLine()?.Trim())
            {
                case "1": AddDevice(); break;
                case "2": DisplayDevices(); break;
                case "3": ControlDevice(true); break;
                case "4": ControlDevice(false); break;
                case "5": Facade.GoodNight(); break;
                case "6": Facade.LeaveHome(); break;
                case "7": CreateGroup(); break;
                case "8": DisplayGroups(); break;
                case "9": AddDeviceToGroup(); break;
                case "10": AddGroupToGroup(); break;
                case "11": ControlGroup(true); break;
                case "12": ControlGroup(false); break;
                case "13": CreateHouseholdUser(); break;
                case "14": CreateFloorAndRoom(); break;
                case "15": AssignDeviceToRoom(); break;
                case "16": Household.Display(); Hub.DisplayFloors(); break;
                case "17": ConfigureTemperatureAutomation(); break;
                case "18": SimulateTemperatureReading(); break;
                case "19": ToggleAutomationRule(); break;
                case "20": Hub.Alerts.DisplayHistory(); break;
                case "21": ApplyEnergyPolicy(); break;
                case "22": Energy.DisplayReport(Hub.GetDevices()); break;
                case "23": Hub.DisplayFloors(); break;
                case "24": ConfigureDailySchedule(); break;
                case "25": CheckDailySchedule(); break;
                case "0": running = false; break;
                default: Console.WriteLine("Invalid choice."); break;
            }
        }
        Console.WriteLine("Smart Home System closed.");
    }

    private static void PrintMenu()
    {
        Console.WriteLine("\n========== SMART HOME AUTOMATION ==========");
        Console.WriteLine("1. Add Device       2. Display Devices");
        Console.WriteLine("3. Turn On Device   4. Turn Off Device");
        Console.WriteLine("5. Good Night Scene 6. Away Scene");
        Console.WriteLine("7. Create Group     8. Display Groups");
        Console.WriteLine("9. Add Device to Group  10. Nest Groups");
        Console.WriteLine("11. Turn On Group   12. Turn Off Group");
        Console.WriteLine("13. Add Household User");
        Console.WriteLine("14. Create Floor and Room");
        Console.WriteLine("15. Assign Device to Room");
        Console.WriteLine("16. Display Household Structure");
        Console.WriteLine("17. Configure Temperature Automation");
        Console.WriteLine("18. Simulate Sensor Reading / Evaluate Rule");
        Console.WriteLine("19. Enable / Disable Automation Rule");
        Console.WriteLine("20. Display Alert History");
        Console.WriteLine("21. Apply Energy Policy");
        Console.WriteLine("22. Energy Report");
        Console.WriteLine("23. Display Floors and Rooms");
        Console.WriteLine("24. Configure Daily Away Schedule");
        Console.WriteLine("25. Check / Run Daily Schedule");
        Console.WriteLine("0. Exit");
    }

    private static void AddDevice()
    {
        Console.WriteLine("Types: Light, AC, TV, Door, Fan, Plug, Temperature");
        Console.Write("Device type: "); string type = Console.ReadLine() ?? "";
        Console.Write("Device name: "); string name = Console.ReadLine() ?? "";
        try { var device = Hub.AddDevice(type, name); Console.WriteLine($"Added {device.Name}. ID = {device.Id}"); }
        catch (ArgumentException ex) { Console.WriteLine(ex.Message); }
    }

    private static void DisplayDevices()
    {
        var devices = Hub.GetDevices();
        if (devices.Count == 0) { Console.WriteLine("No devices registered."); return; }
        foreach (var device in devices) { Console.WriteLine("------------------------------"); device.DisplayInfo(); }
    }

    private static void ControlDevice(bool turnOn)
    {
        DisplayDevices();
        Console.Write("Device ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("Invalid ID."); return; }
        var device = Hub.FindDevice(id);
        if (device == null) { Console.WriteLine("Device not found."); return; }
        if (!device.IsConnected) { Console.WriteLine("Cannot control a disconnected device."); return; }
        if (device.HasFault) { Console.WriteLine("Cannot control a device with a fault."); return; }
        if (turnOn) device.TurnOn(); else device.TurnOff();
    }

    private static void CreateGroup()
    {
        Console.Write("Group name: ");
        try { Hub.CreateGroup(Console.ReadLine() ?? ""); Console.WriteLine("Group created."); }
        catch (ArgumentException ex) { Console.WriteLine(ex.Message); }
    }

    private static void DisplayGroups()
    {
        if (Hub.GetGroups().Count == 0) { Console.WriteLine("No groups created."); return; }
        foreach (var group in Hub.GetGroups()) group.DisplayInfo();
    }

    private static void AddDeviceToGroup()
    {
        Console.Write("Group name: "); string group = Console.ReadLine() ?? "";
        Console.Write("Device type (Light/AC/TV/Door/Fan/Plug/Temperature): "); string type = Console.ReadLine() ?? "";
        Console.Write("Device name: "); string name = Console.ReadLine() ?? "";
        try { var device = Hub.AddDeviceToGroup(group, type, name); Console.WriteLine($"Added {device.Name} to {group} (ID {device.Id})."); }
        catch (ArgumentException ex) { Console.WriteLine(ex.Message); }
    }

    private static void AddGroupToGroup()
    {
        Console.Write("Parent group: "); string parent = Console.ReadLine() ?? "";
        Console.Write("Child group: "); string child = Console.ReadLine() ?? "";
        try { Hub.AddGroupToGroup(parent, child); Console.WriteLine("Nested group added."); }
        catch (ArgumentException ex) { Console.WriteLine(ex.Message); }
    }

    private static void ControlGroup(bool turnOn)
    {
        Console.Write("Group name: "); string name = Console.ReadLine() ?? "";
        try { if (turnOn) Hub.TurnOnGroup(name); else Hub.TurnOffGroup(name); }
        catch (ArgumentException ex) { Console.WriteLine(ex.Message); }
    }

    private static void CreateHouseholdUser()
    {
        Console.Write("User name: "); string name = Console.ReadLine() ?? "";
        Console.Write("Role (Owner/Member/Guest): "); string roleText = Console.ReadLine() ?? "";
        if (!Enum.TryParse<UserRole>(roleText, true, out var role)) { Console.WriteLine("Invalid role."); return; }
        try { Household.AddUser(new HomeUser(name, role)); Console.WriteLine($"{role} user added. Device control: {(role == UserRole.Guest ? "No" : "Yes")}; home management: {(role == UserRole.Owner ? "Yes" : "No")}"); }
        catch (ArgumentException ex) { Console.WriteLine(ex.Message); }
    }

    private static void CreateFloorAndRoom()
    {
        Console.Write("Floor name (existing or new): "); string floorName = Console.ReadLine() ?? "";
        var floor = Hub.FindFloor(floorName);
        try
        {
            if (floor == null) { floor = Hub.CreateFloor(floorName); Household.RegisterFloor(floor); }
            Console.Write("Room name: "); string roomName = Console.ReadLine() ?? "";
            floor.AddRoom(roomName); Console.WriteLine("Room created.");
        }
        catch (ArgumentException ex) { Console.WriteLine(ex.Message); }
    }

    private static void AssignDeviceToRoom()
    {
        DisplayDevices();
        Console.Write("Device ID: "); if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("Invalid ID."); return; }
        Console.Write("Floor name: "); string floor = Console.ReadLine() ?? "";
        Console.Write("Room name: "); string room = Console.ReadLine() ?? "";
        try { Hub.AddDeviceToRoom(id, floor, room); Console.WriteLine("Device assigned to room."); }
        catch (ArgumentException ex) { Console.WriteLine(ex.Message); }
    }

    private static void ConfigureTemperatureAutomation()
    {
        var sensor = Hub.GetDevices().OfType<TemperatureSensor>().FirstOrDefault();
        var ac = Hub.GetDevices().OfType<SmartAC>().FirstOrDefault();
        if (sensor == null || ac == null) { Console.WriteLine("Add at least one Temperature sensor and one AC first."); return; }
        Console.Write("Temperature threshold in C (e.g. 28): ");
        if (!double.TryParse(Console.ReadLine(), out double threshold)) { Console.WriteLine("Invalid threshold."); return; }
        _temperatureRule = new AutomationRule("High Temperature -> AC On", threshold, ac, Hub.Alerts);
        Console.WriteLine($"Rule configured: when {sensor.Name} reads >= {threshold:F1} C, {ac.Name} turns on.");
    }

    private static void SimulateTemperatureReading()
    {
        var sensor = Hub.GetDevices().OfType<TemperatureSensor>().FirstOrDefault();
        if (sensor == null) { Console.WriteLine("Add a Temperature sensor first."); return; }
        Console.Write("Simulated temperature: ");
        if (!double.TryParse(Console.ReadLine(), out double value)) { Console.WriteLine("Invalid temperature."); return; }
        try
        {
            sensor.SetSimulatedTemperature(value);
            if (_temperatureRule == null) Console.WriteLine("No automation rule configured.");
            else _temperatureRule.Evaluate(sensor.ReadTemperature());
            if (value >= 35) Hub.Alerts.Publish($"Critical temperature reading: {value:F1} C.", AlertSeverity.Critical);
        }
        catch (ArgumentOutOfRangeException) { Console.WriteLine("Temperature must be between -50 and 100 C."); }
    }

    private static void ToggleAutomationRule()
    {
        if (_temperatureRule == null) { Console.WriteLine("No rule configured."); return; }
        _temperatureRule.IsEnabled = !_temperatureRule.IsEnabled;
        Console.WriteLine($"Rule is now {(_temperatureRule.IsEnabled ? "ENABLED" : "DISABLED")}.");
    }

    private static void ConfigureDailySchedule()
    {
        Console.Write("Daily execution time (HH:mm): ");
        if (!TimeSpan.TryParse(Console.ReadLine(), out var time) || time < TimeSpan.Zero || time >= TimeSpan.FromDays(1))
        { Console.WriteLine("Invalid time. Use HH:mm, for example 22:00."); return; }
        _dailySchedule = new SmartHomeSystem.Automation.DailySchedule("Daily Away Mode", time, Facade.LeaveHome);
        Console.WriteLine($"Daily Away Mode scheduled for {time}. Select option 25 to check/run it.");
    }

    private static void CheckDailySchedule()
    {
        if (_dailySchedule == null) { Console.WriteLine("No daily schedule configured."); return; }
        if (!_dailySchedule.CheckAndRun(DateTime.Now))
            Console.WriteLine("Schedule not due yet, disabled, or already executed today.");
        else Console.WriteLine("Scheduled routine completed.");
    }

    private static void ApplyEnergyPolicy()
    {
        Console.Write("Policy (Comfort/Eco/Away): "); string name = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
        IEnergyPolicy? policy = name switch
        {
            "comfort" => new ComfortPolicy(),
            "eco" => new EcoPolicy(),
            "away" => new AwayEnergyPolicy(),
            _ => null
        };
        if (policy == null) { Console.WriteLine("Unknown policy."); return; }
        Energy.ApplyPolicy(policy, Hub.GetDevices());
    }
}
