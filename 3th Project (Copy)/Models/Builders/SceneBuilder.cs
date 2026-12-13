using SmartHomeSystem.Models;

namespace SmartHomeSystem.Models.Builders;

public abstract class SceneBuilder
{
    protected Scene scene = null!;

    public void CreateNewScene(string name)
    {
        scene = new Scene(name);
    }

    public abstract void AddLightAction();
    public abstract void AddTVAction();
    public abstract void AddACAction();
    public abstract void AddDoorAction();

    public Scene GetScene()
    {
        return scene;
    }
}