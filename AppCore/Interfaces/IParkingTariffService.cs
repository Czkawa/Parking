using AppCore.Common;
using AppCore.Dtos.Tariffs;

namespace AppCore.Interfaces;

public interface IParkingTariffService
{
    Task<PagedResult<ParkingTariffDto>> GetAllPaged(int page, int size);
    Task<ParkingTariffDto?> GetById(Guid id);
    Task<ParkingTariffDto> Add(CreateTariffDto dto);
    Task<ParkingTariffDto?> Update(Guid id, UpdateTariffDto dto);
    Task<ParkingTariffDto?> ChangeActiveStatus(Guid id, bool isActive);
}
