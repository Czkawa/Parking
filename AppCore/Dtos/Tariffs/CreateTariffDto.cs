using AppCore.Entities;
using AppCore.Enums;

namespace AppCore.Dtos.Tariffs;

public record CreateTariffDto(
    string Name,
    int FreeMinutes,
    decimal HourlyRate,
    decimal DailyMaxRate,
    string Type
)
{
    public ParkingTariff ToEntity()
    {
        return new ParkingTariff
        {
            Name = Name,
            FreeParkingDuration = TimeSpan.FromMinutes(FreeMinutes),
            HourlyRate = HourlyRate,
            DailyMaxRate = DailyMaxRate,
            IsActive = false,
            Type = Enum.Parse<TariffType>(Type)
        };
    }
}
