namespace AppCore.Dtos.Tariffs;

public record UpdateTariffDto(
    string Name,
    int FreeMinutes,
    decimal HourlyRate,
    decimal DailyMaxRate,
    string Type
);
