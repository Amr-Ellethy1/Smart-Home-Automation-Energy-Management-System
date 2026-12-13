namespace SmartHomeSystem.Models;

public interface IScene
{
    string Name { get; set; }

    void Execute();
}