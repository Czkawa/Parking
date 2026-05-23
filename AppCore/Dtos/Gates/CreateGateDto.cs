using AppCore.Entities;
using AppCore.Enums;

namespace AppCore.Dtos.Gates;

public record CreateGateDto(
    string Name,
    string Type,
    string Location
)
{
    public ParkingGate ToEntity()
    {
        return new ParkingGate
        {
            Name = Name,
            Type = Enum.Parse<GateType>(Type),
            Location = Location,
            IsOperational = false
        };
    }
}
