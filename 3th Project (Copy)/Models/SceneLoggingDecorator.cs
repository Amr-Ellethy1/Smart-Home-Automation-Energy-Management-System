namespace SmartHomeSystem.Models;

public class SceneLoggingDecorator : SceneDecorator
{
    public SceneLoggingDecorator(IScene scene)
        : base(scene)
    {
    }

    public override void Execute()
    {
        Console.WriteLine($"[LOG] Starting Scene: {Name}");

        _scene.Execute();

        Console.WriteLine($"[LOG] Scene: {Name} Finished Successfully!");
    }
}