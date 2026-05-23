using AppCore.Common;
using AppCore.Dtos.Gates;
using AppCore.Dtos.Camera;
using AppCore.Entities;
using AppCore.Enums;
using AppCore.Exceptions;
using AppCore.Interfaces;

namespace Infrastructure.Memory;

public class MemoryParkingGateService(IParkingUnitOfWork unit) : IParkingGateService
{
    public async Task<PagedResult<ParkingGateDto>> GetAllPaged(int page, int size)
    {
        var result = await unit.Gates.FindPagedAsync(page, size);
        var items = result.Items.Select(gate => (ParkingGateDto)gate).ToList();

        return new PagedResult<ParkingGateDto>(items, result.TotalCount, result.Page, result.PageSize);
    }

    public async Task<ParkingGateDto?> GetById(Guid id)
    {
        var entity = await unit.Gates.FindByIdAsync(id);
        if (entity is null)
        {
            return null;
        }

        return entity;
    }

    public async Task<ParkingGateDto?> GetByName(string name)
    {
        var entity = await unit.Gates.GetByNameAsync(name);
        if (entity is null)
        {
            return null;
        }

        return entity;
    }

    public async Task<ParkingGateDto> Add(CreateGateDto dto)
    {
        var entity = dto.ToEntity();
        var result = await unit.Gates.AddAsync(entity);
        await unit.SaveChangesAsync();

        return result;
    }

    public async Task<ParkingGateDto?> Update(Guid id, UpdateGateDto dto)
    {
        var entity = await unit.Gates.FindByIdAsync(id);
        if (entity is null)
        {
            return null;
        }

        entity.Name = dto.Name;
        entity.Type = Enum.Parse<GateType>(dto.Type);

        var result = await unit.Gates.UpdateAsync(entity);
        await unit.SaveChangesAsync();

        return result;
    }

    public async Task<ParkingGateDto?> ChangeOperationalStatus(Guid id, bool isOperational)
    {
        var entity = await unit.Gates.FindByIdAsync(id);
        if (entity is null)
        {
            return null;
        }

        entity.IsOperational = isOperational;
        var result = await unit.Gates.UpdateAsync(entity);
        await unit.SaveChangesAsync();

        return result;
    }

    public async Task<CameraCaptureDto> AddCapture(Guid gateId, CreateCameraCaptureDto dto)
    {
        var gate = await unit.Gates.FindByIdAsync(gateId);
        if (gate is null)
        {
            throw new GateNotFoundException($"Gate with id={gateId} not found!");
        }

        var capture = new CameraCapture
        {
            ParkingGateId = gateId,
            ParkingGate = gate,
            GateName = gate.Name,
            LicensePlate = dto.LicensePlate,
            DetectedBrand = dto.Brand,
            DetectedColor = dto.Color,
            CapturedAt = DateTime.Now,
            ImagePath = dto.ImagePath ?? string.Empty,
            Type = Enum.Parse<CaptureType>(dto.Type)
        };

        var result = await unit.Captures.AddAsync(capture);
        gate.CameraCaptures.Add(result);
        await unit.SaveChangesAsync();

        return MapCapture(result);
    }

    public async Task<PagedResult<CameraCaptureDto>?> GetCaptures(Guid gateId, int page, int size)
    {
        var gate = await unit.Gates.FindByIdAsync(gateId);
        if (gate is null)
        {
            return null;
        }

        var result = await unit.Captures.GetByGateIdAsync(gateId);
        var items = result
            .Skip((page - 1) * size)
            .Take(size)
            .Select(MapCapture)
            .ToList();

        return new PagedResult<CameraCaptureDto>(items, result.Count(), page, size);
    }

    public async Task<bool> RemoveCapture(Guid gateId, Guid captureId)
    {
        var gate = await unit.Gates.FindByIdAsync(gateId);
        if (gate is null)
        {
            return false;
        }

        var capture = await unit.Captures.GetByGateIdAndCaptureIdAsync(gateId, captureId);
        if (capture is null)
        {
            return false;
        }

        await unit.Captures.RemoveByIdAsync(captureId);
        gate.CameraCaptures.Remove(capture);
        await unit.SaveChangesAsync();

        return true;
    }

    private static CameraCaptureDto MapCapture(CameraCapture capture)
    {
        return new CameraCaptureDto(
            capture.Id,
            capture.ParkingGateId,
            capture.LicensePlate,
            capture.DetectedBrand,
            capture.DetectedColor,
            capture.GateName,
            capture.CapturedAt,
            capture.ImagePath,
            capture.Type.ToString()
        );
    }
}
