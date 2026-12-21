using Backend.Common;
using Backend.Modules.Departments.Dtos;
using Backend.Modules.Departments.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Modules.Departments.Controllers;

[Authorize]
[ApiController]
[Route("/api/v1/[controller]")]
public class DepartmentsController(DepartmentService service) : ControllerBase
{
    private readonly DepartmentService _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("{uuid:guid}")]
    public async Task<IActionResult> GetOne(Guid uuid) =>
        this.ToActionResult(await _service.GetByUuidAsync(uuid), value => Ok(value));

    [HttpPost]
    public async Task<IActionResult> Create(DepartmentRequestDto dto) =>
        this.ToActionResult(await _service.CreateAsync(dto),
            created => Created($"/api/v1/departments/{created.Uuid}", created));

    [HttpPut("{uuid:guid}")]
    public async Task<IActionResult> Update(Guid uuid, DepartmentRequestDto dto) =>
        this.ToActionResult(await _service.UpdateAsync(uuid, dto), value => Ok(value));

    [HttpDelete("{uuid:guid}")]
    public async Task<IActionResult> Delete(Guid uuid) =>
        this.ToActionResult(await _service.DeleteAsync(uuid), _ => NoContent());
}
