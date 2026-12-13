namespace SmartHomeSystem.Domain.Devices;

public class SmartPlug : Device
{
    public SmartPlug(string name) : base(name, 5) { }
    public override void TurnOn() { IsOn = true; Console.WriteLine($"{Name} Plug is ON"); }
    public override void TurnOff() { IsOn = false; Console.WriteLine($"{Name} Plug is OFF"); }
}
