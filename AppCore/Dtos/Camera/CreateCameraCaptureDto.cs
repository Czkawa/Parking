namespace AppCore.Dtos.Camera;

public record CreateCameraCaptureDto(
    string LicensePlate,
    string Brand,
    string Color,
    string? ImagePath,
    string Type
);
