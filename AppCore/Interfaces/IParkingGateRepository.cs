using AppCore.Entities;

namespace AppCore.Interfaces;

public interface IParkingGateRepository : IGenericRepositoryAsync<ParkingGate>
{
    // Zwrócenie bramy na podstawie nazwy
    Task<ParkingGate?> GetByNameAsync(string name);
}
