using SmartHomeSystem.Controllers;
using SmartHomeSystem.Models;
using SmartHomeSystem.Models.Builders;

namespace SmartHomeSystem.Facades;

public class HomeFacade
{
    private readonly HomeHubController _hub;
    public HomeFacade(HomeHubController hub) => _hub = hub;
    public void LeaveHome() => ExecuteScene(new AwayModeSceneBuilder(_hub), false);
    public void GoodNight() => ExecuteScene(new GoodNightSceneBuilder(_hub), true);
    private static void ExecuteScene(SceneBuilder builder, bool goodNight)
    {
        var director = new SceneDirector();
        if (goodNight) director.BuildGoodNightScene(builder); else director.BuildAwayModeScene(builder);
        IScene decorated = new SceneLoggingDecorator(builder.GetScene()); decorated.Execute();
    }
}
