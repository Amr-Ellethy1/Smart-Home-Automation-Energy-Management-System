
namespace SmartHomeSystem.Domain.Devices;

public class SmartAC : Device
{
    public int Temperature { get; set; }

    public SmartAC(string name)
        : base(name, 1500)
    {
        Temperature = 24;
    }

    public override void TurnOn()
    {
        IsOn = true;
        Console.WriteLine($"{Name} AC is ON");
    }

    public override void TurnOff()
    {
        IsOn = false;
        Console.WriteLine($"{Name} AC is OFF");
    }

    public void SetTemperature(int value)
    {
        Temperature = value;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Temperature: {Temperature} C");
    }
}
