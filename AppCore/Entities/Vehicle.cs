using AppCore.Common;

namespace AppCore.Entities;

public class Vehicle : EntityBase
{
    public string LicensePlate { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    
    public ICollection<ParkingSession> Sessions { get; set; } = new List<ParkingSession>();
}