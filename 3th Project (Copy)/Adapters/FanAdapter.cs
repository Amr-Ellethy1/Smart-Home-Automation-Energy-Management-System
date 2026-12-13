using SmartHomeSystem.Domain.Devices;

namespace SmartHomeSystem.Adapters;

public class FanAdapter : Device
{
    private readonly LegacyFan _legacyFan;

    public FanAdapter(string name) : base(name, 75)
    {
        _legacyFan = new LegacyFan();
    }

    public override void TurnOn()
    {
        _legacyFan.StartFan();
        IsOn = true;
    }

    public override void TurnOff()
    {
        _legacyFan.StopFan();
        IsOn = false;
    }
}