using AppCore.Entities;
using AppCore.Interfaces;

namespace Infrastructure.Memory;

public class MemoryCameraCaptureRepository : MemoryGenericRepository<CameraCapture>, ICameraCaptureRepository
{
    public Task<IEnumerable<CameraCapture>> GetByGateIdAsync(Guid gateId)
    {
        var captures = _data.Values.Where(capture => capture.ParkingGateId == gateId);
        return Task.FromResult(captures);
    }

    public Task<CameraCapture?> GetByGateIdAndCaptureIdAsync(Guid gateId, Guid captureId)
    {
        var capture = _data.Values.FirstOrDefault(item => item.ParkingGateId == gateId && item.Id == captureId);
        return Task.FromResult(capture);
    }
}
