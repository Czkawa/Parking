using AppCore.Authorization;
using AppCore.Interfaces;
using AppCore.Dtos.Camera;
using AppCore.Dtos.Gates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class GatesController(IParkingGateService service) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = nameof(AppPolicies.AdminOnly))]
    public async Task<IActionResult> GetAllGates([FromQuery] int page = 1, [FromQuery] int size = 10)
    {
        return Ok(await service.GetAllPaged(page, size));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetGate(Guid id)
    {
        var dto = await service.GetById(id);
        if (dto is null)
        {
            return NotFound();
        }

        return Ok(dto);
    }

    [HttpPost]
    [Authorize(Policy = nameof(AppPolicies.AdminOnly))]
    public async Task<IActionResult> CreateGate([FromBody] CreateGateDto dto)
    {
        var result = await service.Add(dto);
        return CreatedAtAction(nameof(GetGate), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = nameof(AppPolicies.AdminOnly))]
    public async Task<IActionResult> UpdateGate(Guid id, [FromBody] UpdateGateDto dto)
    {
        var result = await service.Update(id, dto);
        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpPatch("{id:guid}/enable")]
    [Authorize(Policy = nameof(AppPolicies.AdminOnly))]
    public async Task<IActionResult> EnableGate(Guid id)
    {
        var result = await service.ChangeOperationalStatus(id, true);
        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpPatch("{id:guid}/disable")]
    [Authorize(Policy = nameof(AppPolicies.AdminOnly))]
    public async Task<IActionResult> DisableGate(Guid id)
    {
        var result = await service.ChangeOperationalStatus(id, false);
        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpPost("{gateId:guid}/captures")]
    [ProducesResponseType(typeof(CameraCaptureDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddCameraCapture([FromRoute] Guid gateId, [FromBody] CreateCameraCaptureDto dto)
    {
        var capture = await service.AddCapture(gateId, dto);
        return CreatedAtAction(nameof(GetCaptures), new { gateId }, capture);
    }

    [HttpGet("{gateId:guid}/captures")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCaptures([FromRoute] Guid gateId, [FromQuery] int page = 1, [FromQuery] int size = 10)
    {
        var captures = await service.GetCaptures(gateId, page, size);
        if (captures is null)
        {
            return NotFound();
        }

        return Ok(captures);
    }

    [HttpDelete("{gateId:guid}/captures/{captureId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteCapture([FromRoute] Guid gateId, [FromRoute] Guid captureId)
    {
        var removed = await service.RemoveCapture(gateId, captureId);
        if (!removed)
        {
            return NotFound();
        }

        return NoContent();
    }
}
