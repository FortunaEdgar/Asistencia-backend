using Backend.Common;
using Backend.Modules.Departments.Repositories;
using Backend.Modules.Employees.Dtos;
using Backend.Modules.Employees.Entities;
using Backend.Modules.Employees.Repositories;

namespace Backend.Modules.Employees.Services;

public class EmployeeService(EmployeeRepository repository, DepartmentRepository departmentRepository)
{
    private readonly EmployeeRepository _repository = repository;
    private readonly DepartmentRepository _departmentRepository = departmentRepository;

    public async Task<List<EmployeeResponseDto>> GetAllAsync(Guid? departmentUuid, string? search)
    {
        var employees = await _repository.GetAllAsync(departmentUuid, search);
        return employees.Select(ToDto).ToList();
    }

    public async Task<Result<EmployeeResponseDto>> GetByUuidAsync(Guid uuid)
    {
        var employee = await _repository.GetByUuidAsync(uuid);
        return employee is null
            ? Result<EmployeeResponseDto>.NotFound("Empleado no encontrado")
            : Result<EmployeeResponseDto>.Ok(ToDto(employee));
    }

    public async Task<Result<EmployeeResponseDto>> CreateAsync(EmployeeRequestDto dto)
    {
        var department = await _departmentRepository.GetByUuidAsync(dto.DepartmentUuid!.Value);
        if (department is null) return Result<EmployeeResponseDto>.Invalid("El departamento seleccionado no existe");

        var code = dto.Code.Trim().ToUpper();
        var email = dto.Email.Trim().ToLower();
        if (await _repository.CodeExistsAsync(code))
            return Result<EmployeeResponseDto>.Conflict("Ya existe un empleado con ese código");
        if (await _repository.EmailExistsAsync(email))
            return Result<EmployeeResponseDto>.Conflict("Ya existe un empleado con ese email");

        var employee = new Employee
        {
            Uuid = Guid.NewGuid(),
            Code = code,
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            Email = email,
            Phone = string.IsNullOrWhiteSpace(dto.Phone) ? null : dto.Phone.Trim(),
            Position = dto.Position.Trim(),
            HireDate = dto.HireDate!.Value,
            IsActive = dto.IsActive,
            DepartmentId = department.Id,
            Department = department,
        };
        await _repository.CreateAsync(employee);
        return Result<EmployeeResponseDto>.Ok(ToDto(employee));
    }

    public async Task<Result<EmployeeResponseDto>> UpdateAsync(Guid uuid, EmployeeRequestDto dto)
    {
        var employee = await _repository.GetByUuidAsync(uuid);
        if (employee is null) return Result<EmployeeResponseDto>.NotFound("Empleado no encontrado");

        var department = await _departmentRepository.GetByUuidAsync(dto.DepartmentUuid!.Value);
        if (department is null) return Result<EmployeeResponseDto>.Invalid("El departamento seleccionado no existe");

        var code = dto.Code.Trim().ToUpper();
        var email = dto.Email.Trim().ToLower();
        if (await _repository.CodeExistsAsync(code, employee.Id))
            return Result<EmployeeResponseDto>.Conflict("Ya existe un empleado con ese código");
        if (await _repository.EmailExistsAsync(email, employee.Id))
            return Result<EmployeeResponseDto>.Conflict("Ya existe un empleado con ese email");

        employee.Code = code;
        employee.FirstName = dto.FirstName.Trim();
        employee.LastName = dto.LastName.Trim();
        employee.Email = email;
        employee.Phone = string.IsNullOrWhiteSpace(dto.Phone) ? null : dto.Phone.Trim();
        employee.Position = dto.Position.Trim();
        employee.HireDate = dto.HireDate!.Value;
        employee.IsActive = dto.IsActive;
        employee.DepartmentId = department.Id;
        employee.Department = department;

        await _repository.UpdateAsync();
        return Result<EmployeeResponseDto>.Ok(ToDto(employee));
    }

    public async Task<Result<bool>> DeleteAsync(Guid uuid)
    {
        var employee = await _repository.GetByUuidAsync(uuid);
        if (employee is null) return Result<bool>.NotFound("Empleado no encontrado");

        // Al borrar el empleado, la base borra también sus asistencias (cascade)
        await _repository.DeleteAsync(employee);
        return Result<bool>.Ok(true);
    }

    private static EmployeeResponseDto ToDto(Employee e) => new()
    {
        Uuid = e.Uuid,
        Code = e.Code,
        FirstName = e.FirstName,
        LastName = e.LastName,
        FullName = $"{e.FirstName} {e.LastName}",
        Email = e.Email,
        Phone = e.Phone,
        Position = e.Position,
        HireDate = e.HireDate,
        IsActive = e.IsActive,
        DepartmentUuid = e.Department.Uuid,
        DepartmentName = e.Department.Name,
    };
}
