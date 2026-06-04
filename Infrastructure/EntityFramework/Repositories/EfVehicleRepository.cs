using AppCore.Entities;
using AppCore.Interfaces;
using Infrastructure.EntityFramework.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EntityFramework.Repositories;

public class EfVehicleRepository(ParkingDbContext context)
    : EfGenericRepository<Vehicle>(context.Vehicles), IVehicleRepository
{
    public async Task<Vehicle?> GetByLicensePlateAsync(string licensePlate)
    {
        return await context.Vehicles.FirstOrDefaultAsync(vehicle => vehicle.LicensePlate == licensePlate);
    }
}
