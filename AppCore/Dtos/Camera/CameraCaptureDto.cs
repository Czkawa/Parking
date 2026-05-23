namespace AppCore.Dtos.Camera;

public record CameraCaptureDto(
    Guid Id,
    Guid ParkingGateId,
    string LicensePlate,
    string Brand,
    string Color,
    string GateName,
    DateTime CapturedAt,
    string? ImagePath,
    string Type
);
