using Backend.Common;
using Backend.Modules.Attendances.Dtos;
using Backend.Modules.Attendances.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Modules.Attendances.Controllers;

[Authorize]
[ApiController]
[Route("/api/v1/[controller]")]
public class AttendancesController(AttendanceService service) : ControllerBase
{
    private readonly AttendanceService _service = service;

    // GET /api/v1/attendances?date=2026-12-19&employeeUuid=...
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] DateOnly? date, [FromQuery] Guid? employeeUuid) =>
        Ok(await _service.GetAllAsync(date, employeeUuid));

    [HttpGet("{uuid:guid}")]
    public async Task<IActionResult> GetOne(Guid uuid) =>
        this.ToActionResult(await _service.GetByUuidAsync(uuid), value => Ok(value));

    [HttpPost]
    public async Task<IActionResult> Create(AttendanceRequestDto dto) =>
        this.ToActionResult(await _service.CreateAsync(dto),
            created => Created($"/api/v1/attendances/{created.Uuid}", created));

    [HttpPut("{uuid:guid}")]
    public async Task<IActionResult> Update(Guid uuid, AttendanceRequestDto dto) =>
        this.ToActionResult(await _service.UpdateAsync(uuid, dto), value => Ok(value));

    [HttpDelete("{uuid:guid}")]
    public async Task<IActionResult> Delete(Guid uuid) =>
        this.ToActionResult(await _service.DeleteAsync(uuid), _ => NoContent());
}
