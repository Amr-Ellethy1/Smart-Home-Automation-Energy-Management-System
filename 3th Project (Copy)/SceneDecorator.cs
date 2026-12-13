namespace SmartHomeSystem.Models;

public abstract class SceneDecorator : IScene
{
    protected readonly IScene _scene;

    protected SceneDecorator(IScene scene)
    {
        _scene = scene;
    }

    public string Name
    {
        get => _scene.Name;
        set => _scene.Name = value;
    }

    public virtual void Execute()
    {
        _scene.Execute();
    }
}