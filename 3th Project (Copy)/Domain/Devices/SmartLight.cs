
namespace SmartHomeSystem.Domain.Devices;

public class SmartLight : Device
{
    public int Brightness { get; set; }

    public SmartLight(string name)
        : base(name, 12)
    {
        Brightness = 100;
    }

    public override void TurnOn()
    {
        IsOn = true;
        Console.WriteLine($"{Name} Light is ON");
    }

    public override void TurnOff()
    {
        IsOn = false;
        Console.WriteLine($"{Name} Light is OFF");
    }

    public void SetBrightness(int value)
    {
        Brightness = Math.Clamp(value, 0, 100);
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Brightness: {Brightness}%");
    }
}
