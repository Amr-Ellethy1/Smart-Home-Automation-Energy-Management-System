using SmartHomeSystem.Models;
using SmartHomeSystem.Controllers;
using SmartHomeSystem.Domain.Devices;

namespace SmartHomeSystem.Models.Builders;

public class GoodNightSceneBuilder : SceneBuilder
{
    private readonly HomeHubController _hub;
    public GoodNightSceneBuilder(HomeHubController hub) => _hub = hub;
    public override void AddLightAction()
    {
        foreach (var device in _hub.GetDevices().OfType<SmartLight>())
            scene.AddAction(device.TurnOff);
    }
    public override void AddTVAction()
    {
        foreach (var device in _hub.GetDevices().OfType<SmartTV>())
            scene.AddAction(device.TurnOff);
    }
    public override void AddACAction()
    {
        foreach (var ac in _hub.GetDevices().OfType<SmartAC>())
            scene.AddAction(() => { ac.SetTemperature(22); ac.TurnOn(); });
        foreach (var plug in _hub.GetDevices().OfType<SmartPlug>())
            scene.AddAction(plug.TurnOff);
        foreach (var fan in _hub.GetDevices().Where(d => d is SmartHomeSystem.Adapters.FanAdapter))
            scene.AddAction(fan.TurnOff);
    }
    public override void AddDoorAction()
    {
        foreach (var door in _hub.GetDevices().OfType<SmartDoor>())
            scene.AddAction(door.Lock);
    }
}
