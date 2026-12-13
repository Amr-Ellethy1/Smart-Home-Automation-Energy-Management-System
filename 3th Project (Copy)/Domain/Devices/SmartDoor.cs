namespace SmartHomeSystem.Domain.Devices;

public class SmartDoor : Device
{
    public bool IsLocked { get; private set; }
    public SmartDoor(string name) : base(name, 2) => IsLocked = true;
    public void Lock() { IsLocked = true; IsOn = false; Console.WriteLine($"{Name} Door is Locked"); }
    public void Unlock() { IsLocked = false; IsOn = true; Console.WriteLine($"{Name} Door is Unlocked"); }
    public override void TurnOn() => Unlock();
    public override void TurnOff() => Lock();
    public override void DisplayInfo()
    {
        Console.WriteLine($"ID: {Id} | Name: {Name}");
        Console.WriteLine($"Door Status: {(IsLocked ? "Locked" : "Unlocked")}");
        Console.WriteLine($"Connection: {(IsConnected ? "Connected" : "Disconnected")} | Fault: {(HasFault ? "Yes" : "No")}");
    }
}
