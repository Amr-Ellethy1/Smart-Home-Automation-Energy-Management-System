namespace SmartHomeSystem.Monitoring;

public interface IHomeObserver
{
    void OnAlert(HomeAlert alert);
}
