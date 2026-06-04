using AppCore.Entities;
using AppCore.Interfaces;
using Infrastructure.EntityFramework.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EntityFramework.Repositories;

public class EfParkingGateRepository(ParkingDbContext context)
    : EfGenericRepository<ParkingGate>(context.Gates), IParkingGateRepository
{
    public async Task<ParkingGate?> GetByNameAsync(string name)
    {
        return await context.Gates.FirstOrDefaultAsync(gate => gate.Name == name);
    }
}
