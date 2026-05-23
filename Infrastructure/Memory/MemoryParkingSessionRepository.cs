using AppCore.Entities;
using AppCore.Interfaces;

namespace Infrastructure.Memory;

public class MemoryParkingSessionRepository : MemoryGenericRepository<ParkingSession>, IParkingSessionRepository
{
    public Task<IEnumerable<ParkingSession>> GetSessionsByLicensePlateAsync(string licensePlate)
    {
        var sessions = _data.Values.Where(s => s.Vehicle.LicensePlate == licensePlate);
        return Task.FromResult(sessions);
    }

    public Task<IEnumerable<ParkingSession>> GetActiveSessionsAsync()
    {
        var sessions = _data.Values.Where(s => s.IsActive);
        return Task.FromResult(sessions);
    }

    public Task<IEnumerable<ParkingSession>> GetFullHistoryByLicensePlateAsync(string licensePlate)
    {
        var sessions = _data.Values.Where(s => s.Vehicle.LicensePlate == licensePlate);
        return Task.FromResult(sessions);
    }
}
