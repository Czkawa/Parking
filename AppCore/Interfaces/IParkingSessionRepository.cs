using AppCore.Entities;

namespace AppCore.Interfaces;

public interface IParkingSessionRepository : IGenericRepositoryAsync<ParkingSession>
{
    Task<IEnumerable<ParkingSession>> GetSessionsByLicensePlateAsync(string licensePlate);
    
    Task<IEnumerable<ParkingSession>> GetActiveSessionsAsync();
    
    Task<IEnumerable<ParkingSession>> GetFullHistoryByLicensePlateAsync(string licensePlate);
}
