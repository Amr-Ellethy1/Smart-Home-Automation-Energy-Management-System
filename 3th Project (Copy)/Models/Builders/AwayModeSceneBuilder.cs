using SmartHomeSystem.Models;
using SmartHomeSystem.Controllers;
using SmartHomeSystem.Domain.Devices;

namespace SmartHomeSystem.Models.Builders;

public class AwayModeSceneBuilder : SceneBuilder
{
    private readonly HomeHubController _hub;
    public AwayModeSceneBuilder(HomeHubController hub) => _hub = hub;
    public override void AddLightAction()
    {
        foreach (var device in _hub.GetDevices().OfType<SmartLight>()) scene.AddAction(device.TurnOff);
        foreach (var device in _hub.GetDevices().OfType<SmartPlug>()) scene.AddAction(device.TurnOff);
    }
    public override void AddTVAction()
    {
        foreach (var device in _hub.GetDevices().OfType<SmartTV>()) scene.AddAction(device.TurnOff);
        foreach (var device in _hub.GetDevices().Where(d => d is SmartHomeSystem.Adapters.FanAdapter)) scene.AddAction(device.TurnOff);
    }
    public override void AddACAction()
    {
        foreach (var device in _hub.GetDevices().OfType<SmartAC>()) scene.AddAction(device.TurnOff);
    }
    public override void AddDoorAction()
    {
        foreach (var device in _hub.GetDevices().OfType<SmartDoor>()) scene.AddAction(device.Lock);
    }
}
