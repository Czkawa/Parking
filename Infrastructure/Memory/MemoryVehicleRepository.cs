using AppCore.Entities;
using AppCore.Interfaces;

namespace Infrastructure.Memory;

public class MemoryVehicleRepository : MemoryGenericRepository<Vehicle>, IVehicleRepository
{
    public Task<Vehicle?> GetByLicensePlateAsync(string licensePlate)
    {
        var vehicle = _data.Values.FirstOrDefault(v => v.LicensePlate == licensePlate);
        return Task.FromResult(vehicle);
    }
}
