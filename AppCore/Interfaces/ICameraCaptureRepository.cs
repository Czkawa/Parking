using AppCore.Entities;

namespace AppCore.Interfaces;

public interface ICameraCaptureRepository : IGenericRepositoryAsync<CameraCapture>
{
    Task<IEnumerable<CameraCapture>> GetByGateIdAsync(Guid gateId);
    Task<CameraCapture?> GetByGateIdAndCaptureIdAsync(Guid gateId, Guid captureId);
}
