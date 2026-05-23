using AppCore.Common;
using AppCore.Dtos.Camera;
using AppCore.Dtos.Gates;

namespace AppCore.Interfaces;

public interface IParkingGateService
{
    Task<PagedResult<ParkingGateDto>> GetAllPaged(int page, int size);
    Task<ParkingGateDto?> GetById(Guid id);
    Task<ParkingGateDto?> GetByName(string name);
    Task<ParkingGateDto> Add(CreateGateDto dto);
    Task<ParkingGateDto?> Update(Guid id, UpdateGateDto dto);
    Task<ParkingGateDto?> ChangeOperationalStatus(Guid id, bool isOperational);
    Task<CameraCaptureDto> AddCapture(Guid gateId, CreateCameraCaptureDto dto);
    Task<PagedResult<CameraCaptureDto>?> GetCaptures(Guid gateId, int page, int size);
    Task<bool> RemoveCapture(Guid gateId, Guid captureId);
}
