using AppCore.Common;
using AppCore.Dtos.Tariffs;
using AppCore.Entities;
using AppCore.Enums;
using AppCore.Interfaces;

namespace AppCore.Services;

public class ParkingTariffService(IParkingUnitOfWork unit) : IParkingTariffService
{
    public async Task<PagedResult<ParkingTariffDto>> GetAllPaged(int page, int size)
    {
        var result = await unit.Tariffs.FindPagedAsync(page, size);
        var items = result.Items.Select(MapTariff).ToList();

        return new PagedResult<ParkingTariffDto>(items, result.TotalCount, result.Page, result.PageSize);
    }

    public async Task<ParkingTariffDto?> GetById(Guid id)
    {
        var entity = await unit.Tariffs.FindByIdAsync(id);
        if (entity is null)
        {
            return null;
        }

        return MapTariff(entity);
    }

    public async Task<ParkingTariffDto> Add(CreateTariffDto dto)
    {
        var entity = dto.ToEntity();
        var result = await unit.Tariffs.AddAsync(entity);
        await unit.SaveChangesAsync();

        return MapTariff(result);
    }

    public async Task<ParkingTariffDto?> Update(Guid id, UpdateTariffDto dto)
    {
        var entity = await unit.Tariffs.FindByIdAsync(id);
        if (entity is null)
        {
            return null;
        }

        entity.Name = dto.Name;
        entity.FreeParkingDuration = TimeSpan.FromMinutes(dto.FreeMinutes);
        entity.HourlyRate = dto.HourlyRate;
        entity.DailyMaxRate = dto.DailyMaxRate;
        entity.Type = Enum.Parse<TariffType>(dto.Type);

        var result = await unit.Tariffs.UpdateAsync(entity);
        await unit.SaveChangesAsync();

        return MapTariff(result);
    }

    public async Task<ParkingTariffDto?> ChangeActiveStatus(Guid id, bool isActive)
    {
        var entity = await unit.Tariffs.FindByIdAsync(id);
        if (entity is null)
        {
            return null;
        }

        entity.IsActive = isActive;
        var result = await unit.Tariffs.UpdateAsync(entity);
        await unit.SaveChangesAsync();

        return MapTariff(result);
    }

    private static ParkingTariffDto MapTariff(ParkingTariff tariff)
    {
        return new ParkingTariffDto(
            tariff.Id,
            tariff.Name,
            tariff.FreeParkingDuration,
            tariff.HourlyRate,
            tariff.DailyMaxRate,
            tariff.IsActive,
            tariff.Type.ToString()
        );
    }
}
