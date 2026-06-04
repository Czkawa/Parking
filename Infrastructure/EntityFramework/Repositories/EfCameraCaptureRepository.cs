using AppCore.Entities;
using AppCore.Interfaces;
using Infrastructure.EntityFramework.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EntityFramework.Repositories;

public class EfCameraCaptureRepository(ParkingDbContext context)
    : EfGenericRepository<CameraCapture>(context.CameraCaptures), ICameraCaptureRepository
{
    public async Task<IEnumerable<CameraCapture>> GetByGateIdAsync(Guid gateId)
    {
        return await context.CameraCaptures
            .Where(capture => capture.ParkingGateId == gateId)
            .ToListAsync();
    }

    public async Task<CameraCapture?> GetByGateIdAndCaptureIdAsync(Guid gateId, Guid captureId)
    {
        return await context.CameraCaptures
            .FirstOrDefaultAsync(capture => capture.ParkingGateId == gateId && capture.Id == captureId);
    }
}
