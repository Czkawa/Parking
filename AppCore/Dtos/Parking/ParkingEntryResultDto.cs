using AppCore.Dtos.Vehicles;

namespace AppCore.Dtos.Parking;

public record ParkingEntryResultDto(
    Guid SessionId,
    VehicleDto Vehicle,
    string GateName,
    DateTime EntryTime,
    string Message
);