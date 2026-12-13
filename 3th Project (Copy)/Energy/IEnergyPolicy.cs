using SmartHomeSystem.Domain.Devices;

namespace SmartHomeSystem.Energy;

public interface IEnergyPolicy
{
    string Name { get; }
    void Apply(IEnumerable<Device> devices);
}
