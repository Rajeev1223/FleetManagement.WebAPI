using System.ComponentModel.DataAnnotations;
using FleetManagement.WebAPI.DTOs;
using FleetManagement.WebAPI.Interfaces;
using FleetManagement.WebAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace FleetManagement.WebAPI.Controllers;
[ApiController, Authorize(Roles = "Admin,Reader"), Route("api/vehicles")]
public sealed class VehiclesController(IVehicleService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Vehicle>>> List(
        [FromQuery, Range(0, 1000000)] int offset = 0,
        [FromQuery, Range(1, 100)] int pageSize = 20, CancellationToken ct = default) =>
        Ok(await service.ListAsync(offset, pageSize, ct));

    [HttpGet("{id:int:min(1)}")]
    public async Task<ActionResult<Vehicle>> Get(int id, CancellationToken ct)
    {
        var item = await service.GetAsync(id, ct);
        if (item is null) return NotFound();
        return Ok(item);
    }
    [HttpPost, Authorize(Roles = "Admin")]
    public async Task<ActionResult<Vehicle>> Create(VehicleRequest request, CancellationToken ct)
    {
        var item = await service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = item.Id }, item);
    }
    [HttpPut("{id:int:min(1)}"), Authorize(Roles = "Admin")]
    public async Task<ActionResult<Vehicle>> Update(int id, VehicleRequest request, CancellationToken ct)
    {
        var item = await service.UpdateAsync(id, request, ct);
        if (item is null) return NotFound();
        return Ok(item);
    }
    [HttpDelete("{id:int:min(1)}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        if (!await service.DeleteAsync(id, ct)) return NotFound();
        return NoContent();
    }
}
