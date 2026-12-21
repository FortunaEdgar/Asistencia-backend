using Backend.Common;
using Backend.Modules.Employees.Dtos;
using Backend.Modules.Employees.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Modules.Employees.Controllers;

[Authorize]
[ApiController]
[Route("/api/v1/[controller]")]
public class EmployeesController(EmployeeService service) : ControllerBase
{
    private readonly EmployeeService _service = service;

    // GET /api/v1/employees?departmentUuid=...&search=...
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] Guid? departmentUuid, [FromQuery] string? search) =>
        Ok(await _service.GetAllAsync(departmentUuid, search));

    [HttpGet("{uuid:guid}")]
    public async Task<IActionResult> GetOne(Guid uuid) =>
        this.ToActionResult(await _service.GetByUuidAsync(uuid), value => Ok(value));

    [HttpPost]
    public async Task<IActionResult> Create(EmployeeRequestDto dto) =>
        this.ToActionResult(await _service.CreateAsync(dto),
            created => Created($"/api/v1/employees/{created.Uuid}", created));

    [HttpPut("{uuid:guid}")]
    public async Task<IActionResult> Update(Guid uuid, EmployeeRequestDto dto) =>
        this.ToActionResult(await _service.UpdateAsync(uuid, dto), value => Ok(value));

    [HttpDelete("{uuid:guid}")]
    public async Task<IActionResult> Delete(Guid uuid) =>
        this.ToActionResult(await _service.DeleteAsync(uuid), _ => NoContent());
}
