using AppCore.Entities;
using AppCore.Interfaces;
using Infrastructure.EntityFramework.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EntityFramework.Repositories;

public class EfParkingSessionRepository(ParkingDbContext context)
    : EfGenericRepository<ParkingSession>(context.Sessions), IParkingSessionRepository
{
    public async Task<IEnumerable<ParkingSession>> GetSessionsByLicensePlateAsync(string licensePlate)
    {
        return await context.Sessions
            .Include(session => session.Vehicle)
            .Where(session => session.Vehicle.LicensePlate == licensePlate)
            .ToListAsync();
    }

    public async Task<IEnumerable<ParkingSession>> GetActiveSessionsAsync()
    {
        return await context.Sessions
            .Include(session => session.Vehicle)
            .Where(session => session.IsActive)
            .ToListAsync();
    }

    public async Task<IEnumerable<ParkingSession>> GetFullHistoryByLicensePlateAsync(string licensePlate)
    {
        return await context.Sessions
            .Include(session => session.Vehicle)
            .Where(session => session.Vehicle.LicensePlate == licensePlate)
            .ToListAsync();
    }
}
