using AppCore.Interfaces;
using Infrastructure.EntityFramework.Context;

namespace Infrastructure.EntityFramework.UnitOfWork;

public class EfParkingUnitOfWork(
    IVehicleRepository vehicleRepository,
    IParkingSessionRepository sessionRepository,
    IParkingGateRepository gateRepository,
    ICameraCaptureRepository captureRepository,
    IParkingTariffRepository tariffRepository,
    ParkingDbContext context) : IParkingUnitOfWork
{
    public IVehicleRepository Vehicles => vehicleRepository;
    public IParkingGateRepository Gates => gateRepository;
    public IParkingSessionRepository Sessions => sessionRepository;
    public ICameraCaptureRepository Captures => captureRepository;
    public IParkingTariffRepository Tariffs => tariffRepository;

    public ValueTask DisposeAsync()
    {
        return context.DisposeAsync();
    }

    public Task<int> SaveChangesAsync()
    {
        return context.SaveChangesAsync();
    }

    public Task BeginTransactionAsync()
    {
        return context.Database.BeginTransactionAsync();
    }

    public Task CommitTransactionAsync()
    {
        return context.Database.CommitTransactionAsync();
    }

    public Task RollbackTransactionAsync()
    {
        return context.Database.RollbackTransactionAsync();
    }
}
