namespace SmartHomeSystem.Models;

public class Scene : IScene
{
    public string Name { get; set; }

    private readonly List<Action> _actions = new();

    public Scene(string name)
    {
        Name = name;
    }

    public void AddAction(Action action)
    {
        _actions.Add(action);
    }

    public void Execute()
    {
        Console.WriteLine($"\nExecuting Scene: {Name}");

        foreach (Action action in _actions)
        {
            action.Invoke();
        }

        Console.WriteLine("Scene Executed Successfully!");
    }
}