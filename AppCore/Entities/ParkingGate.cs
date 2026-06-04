using AppCore.Common;
using AppCore.Dtos.Gates;
using AppCore.Enums;

namespace AppCore.Entities;

public class ParkingGate : EntityBase
{
    public string Name { get; set; } = string.Empty;
    public GateType Type { get; set; }
    public string Location { get; set; } = string.Empty;
    public bool IsOperational { get; set; }
    public ICollection<CameraCapture> CameraCaptures { get; set; } = new List<CameraCapture>();

    public static implicit operator ParkingGateDto(ParkingGate entity)
    {
        return new ParkingGateDto(
            entity.Id,
            entity.Name,
            entity.Type.ToString(),
            entity.Location,
            entity.IsOperational
        );
    }
}