
namespace SmartHomeSystem.Domain.Devices;

public class SmartTV : Device
{
    public int Volume { get; set; }

    public SmartTV(string name)
        : base(name, 120)
    {
        Volume = 30;
    }

    public override void TurnOn()
    {
        IsOn = true;
        Console.WriteLine($"{Name} TV is ON");
    }

    public override void TurnOff()
    {
        IsOn = false;
        Console.WriteLine($"{Name} TV is OFF");
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Volume: {Volume}");
    }
}
