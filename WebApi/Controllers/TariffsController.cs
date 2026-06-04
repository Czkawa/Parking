using AppCore.Authorization;
using AppCore.Dtos.Tariffs;
using AppCore.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("/api/[controller]")]
[Authorize(Policy = nameof(AppPolicies.AdminOnly))]
public class TariffsController(IParkingTariffService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllTariffs([FromQuery] int page = 1, [FromQuery] int size = 10)
    {
        return Ok(await service.GetAllPaged(page, size));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetTariff(Guid id)
    {
        var dto = await service.GetById(id);
        if (dto is null)
        {
            return NotFound();
        }

        return Ok(dto);
    }

    [HttpPost]
    public async Task<IActionResult> CreateTariff([FromBody] CreateTariffDto dto)
    {
        var result = await service.Add(dto);
        return CreatedAtAction(nameof(GetTariff), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateTariff(Guid id, [FromBody] UpdateTariffDto dto)
    {
        var result = await service.Update(id, dto);
        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpPatch("{id:guid}/activate")]
    public async Task<IActionResult> ActivateTariff(Guid id)
    {
        var result = await service.ChangeActiveStatus(id, true);
        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpPatch("{id:guid}/deactivate")]
    public async Task<IActionResult> DeactivateTariff(Guid id)
    {
        var result = await service.ChangeActiveStatus(id, false);
        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }
}
