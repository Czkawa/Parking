using AppCore.Entities;
using AppCore.Interfaces;
using Infrastructure.EntityFramework.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EntityFramework.Repositories;

public class EfParkingTariffRepository(ParkingDbContext context)
    : EfGenericRepository<ParkingTariff>(context.Tariffs), IParkingTariffRepository
{
    public async Task<ParkingTariff?> FindByNameAsync(string name)
    {
        return await context.Tariffs.FirstOrDefaultAsync(tariff => tariff.Name == name);
    }
}
