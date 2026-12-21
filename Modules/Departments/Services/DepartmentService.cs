using Backend.Common;
using Backend.Modules.Departments.Dtos;
using Backend.Modules.Departments.Entities;
using Backend.Modules.Departments.Repositories;

namespace Backend.Modules.Departments.Services;

public class DepartmentService(DepartmentRepository repository)
{
    private readonly DepartmentRepository _repository = repository;

    public async Task<List<DepartmentResponseDto>> GetAllAsync()
    {
        var departments = await _repository.GetAllAsync();
        return departments.Select(ToDto).ToList();
    }

    public async Task<Result<DepartmentResponseDto>> GetByUuidAsync(Guid uuid)
    {
        var department = await _repository.GetByUuidAsync(uuid);
        return department is null
            ? Result<DepartmentResponseDto>.NotFound("Departamento no encontrado")
            : Result<DepartmentResponseDto>.Ok(ToDto(department));
    }

    public async Task<Result<DepartmentResponseDto>> CreateAsync(DepartmentRequestDto dto)
    {
        var name = dto.Name.Trim();
        if (await _repository.NameExistsAsync(name))
            return Result<DepartmentResponseDto>.Conflict("Ya existe un departamento con ese nombre");

        var department = new Department
        {
            Uuid = Guid.NewGuid(),
            Name = name,
            Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
        };
        await _repository.CreateAsync(department);
        return Result<DepartmentResponseDto>.Ok(ToDto(department));
    }

    public async Task<Result<DepartmentResponseDto>> UpdateAsync(Guid uuid, DepartmentRequestDto dto)
    {
        var department = await _repository.GetByUuidAsync(uuid);
        if (department is null) return Result<DepartmentResponseDto>.NotFound("Departamento no encontrado");

        var name = dto.Name.Trim();
        if (await _repository.NameExistsAsync(name, department.Id))
            return Result<DepartmentResponseDto>.Conflict("Ya existe un departamento con ese nombre");

        department.Name = name;
        department.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();
        await _repository.UpdateAsync();
        return Result<DepartmentResponseDto>.Ok(ToDto(department));
    }

    public async Task<Result<bool>> DeleteAsync(Guid uuid)
    {
        var department = await _repository.GetByUuidAsync(uuid);
        if (department is null) return Result<bool>.NotFound("Departamento no encontrado");

        // No se borra un departamento que todavía tiene empleados
        if (department.Employees.Count > 0)
            return Result<bool>.Conflict("No se puede eliminar: el departamento tiene empleados asignados");

        await _repository.DeleteAsync(department);
        return Result<bool>.Ok(true);
    }

    private static DepartmentResponseDto ToDto(Department d) => new()
    {
        Uuid = d.Uuid,
        Name = d.Name,
        Description = d.Description,
        EmployeesCount = d.Employees.Count,
        CreatedAt = d.CreatedAt,
    };
}
