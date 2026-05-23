using AppCore.Dtos.Vehicles;

namespace AppCore.Dtos.Parking;

public record ActiveParkingSessionDto(
    Guid SessionId,
    VehicleDto Vehicle,
    string GateName,
    DateTime EntryTime,
    TimeSpan CurrentDuration
);