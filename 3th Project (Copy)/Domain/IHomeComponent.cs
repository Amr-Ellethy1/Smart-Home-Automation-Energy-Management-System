namespace SmartHomeSystem.Domain;

public interface IHomeComponent
{
    void TurnOn();
    void TurnOff();
    void DisplayInfo();
}