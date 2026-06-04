using AppCore.Entities;
using AppCore.Interfaces;

namespace Infrastructure.Memory;

public class MemoryParkingTariffRepository : MemoryGenericRepository<ParkingTariff>, IParkingTariffRepository
{
    public Task<ParkingTariff?> FindByNameAsync(string name)
    {
        return Task.FromResult(_data.Values.FirstOrDefault(tariff => tariff.Name == name));
    }
}
