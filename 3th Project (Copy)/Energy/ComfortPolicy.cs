using SmartHomeSystem.Domain.Devices;
namespace SmartHomeSystem.Energy;
public class ComfortPolicy : IEnergyPolicy
{
    public string Name => "Comfort";
    public void Apply(IEnumerable<Device> devices) => Console.WriteLine("Comfort policy selected: device states are unchanged.");
}
