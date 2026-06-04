using AppCore.Entities;

namespace AppCore.Interfaces;

public interface IParkingTariffRepository : IGenericRepositoryAsync<ParkingTariff>
{
    Task<ParkingTariff?> FindByNameAsync(string name);
}
