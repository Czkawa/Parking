using AppCore.Entities;
using AppCore.Enums;
using Infrastructure.EntityFramework.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.EntityFramework.Seeders;

public class ParkingDbSeeder(ParkingDbContext context, ILogger<ParkingDbSeeder> logger) : IDataSeeder
{
    public int Order => 2;

    public async Task SeedAsync()
    {
        await SeedTariffsAsync();
        await SeedVehiclesAsync();
    }

    private async Task SeedTariffsAsync()
    {
        var tariffId = Guid.Parse("aaaaaaaa-1111-2222-3333-bbbbbbbbbbbb");
        if (await context.Tariffs.AnyAsync(t => t.Id == tariffId))
        {
            return;
        }

        await context.Tariffs.AddAsync(new ParkingTariff
        {
            Id = tariffId,
            Name = "Default Tariff",
            FreeParkingDuration = TimeSpan.FromMinutes(15),
            HourlyRate = 5.00m,
            DailyMaxRate = 40.00m,
            IsActive = true,
            Type = TariffType.Regular
        });

        await context.SaveChangesAsync();
        logger.LogInformation("Dodano przykładową taryfę.");
    }

    private async Task SeedVehiclesAsync()
    {
        var vehicleId = Guid.Parse("bbbbbbbb-1111-2222-3333-cccccccccccc");
        if (await context.Vehicles.AnyAsync(v => v.Id == vehicleId))
        {
            return;
        }

        await context.Vehicles.AddAsync(new Vehicle
        {
            Id = vehicleId,
            LicensePlate = "KR 12345",
            Brand = "Toyota",
            Color = "Black"
        });

        await context.SaveChangesAsync();
        logger.LogInformation("Dodano przykładowy pojazd.");
    }
}
