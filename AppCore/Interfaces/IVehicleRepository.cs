using AppCore.Entities;

namespace AppCore.Interfaces;

public interface IVehicleRepository : IGenericRepositoryAsync<Vehicle>
{
    Task<Vehicle?> GetByLicensePlateAsync(string licensePlate);
}
