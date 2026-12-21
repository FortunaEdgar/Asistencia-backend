using Backend.Common;
using Backend.Modules.Attendances.Dtos;
using Backend.Modules.Attendances.Entities;
using Backend.Modules.Attendances.Repositories;
using Backend.Modules.Employees.Repositories;

namespace Backend.Modules.Attendances.Services;

public class AttendanceService(
    AttendanceRepository repository,
    EmployeeRepository employeeRepository,
    IConfiguration configuration)
{
    private readonly AttendanceRepository _repository = repository;
    private readonly EmployeeRepository _employeeRepository = employeeRepository;

    // Hora de entrada y minutos de tolerancia, leídos de appsettings.json
    private readonly TimeOnly _startTime = TimeOnly.Parse(configuration["Attendance:StartTime"] ?? "08:00");
    private readonly int _toleranceMinutes = int.Parse(configuration["Attendance:ToleranceMinutes"] ?? "15");

    public async Task<List<AttendanceResponseDto>> GetAllAsync(DateOnly? date, Guid? employeeUuid)
    {
        var attendances = await _repository.GetAllAsync(date, employeeUuid);
        return attendances.Select(ToDto).ToList();
    }

    public async Task<Result<AttendanceResponseDto>> GetByUuidAsync(Guid uuid)
    {
        var attendance = await _repository.GetByUuidAsync(uuid);
        return attendance is null
            ? Result<AttendanceResponseDto>.NotFound("Registro de asistencia no encontrado")
            : Result<AttendanceResponseDto>.Ok(ToDto(attendance));
    }

    public async Task<Result<AttendanceResponseDto>> CreateAsync(AttendanceRequestDto dto)
    {
        var employee = await _employeeRepository.GetByUuidAsync(dto.EmployeeUuid!.Value);
        if (employee is null) return Result<AttendanceResponseDto>.Invalid("El empleado seleccionado no existe");
        if (!employee.IsActive) return Result<AttendanceResponseDto>.Invalid("El empleado está inactivo");

        var error = ValidateTimes(dto);
        if (error is not null) return Result<AttendanceResponseDto>.Invalid(error);

        if (await _repository.ExistsForDayAsync(employee.Id, dto.Date!.Value))
            return Result<AttendanceResponseDto>.Conflict("El empleado ya tiene asistencia registrada ese día");

        var attendance = new Attendance
        {
            Uuid = Guid.NewGuid(),
            EmployeeId = employee.Id,
            Employee = employee,
            Date = dto.Date!.Value,
            CheckIn = dto.CheckIn!.Value,
            CheckOut = dto.CheckOut,
            Status = GetStatus(dto.CheckIn!.Value),
            Notes = string.IsNullOrWhiteSpace(dto.Notes) ? null : dto.Notes.Trim(),
        };
        await _repository.CreateAsync(attendance);
        return Result<AttendanceResponseDto>.Ok(ToDto(attendance));
    }

    public async Task<Result<AttendanceResponseDto>> UpdateAsync(Guid uuid, AttendanceRequestDto dto)
    {
        var attendance = await _repository.GetByUuidAsync(uuid);
        if (attendance is null) return Result<AttendanceResponseDto>.NotFound("Registro de asistencia no encontrado");

        var employee = await _employeeRepository.GetByUuidAsync(dto.EmployeeUuid!.Value);
        if (employee is null) return Result<AttendanceResponseDto>.Invalid("El empleado seleccionado no existe");

        var error = ValidateTimes(dto);
        if (error is not null) return Result<AttendanceResponseDto>.Invalid(error);

        if (await _repository.ExistsForDayAsync(employee.Id, dto.Date!.Value, attendance.Id))
            return Result<AttendanceResponseDto>.Conflict("El empleado ya tiene asistencia registrada ese día");

        attendance.EmployeeId = employee.Id;
        attendance.Employee = employee;
        attendance.Date = dto.Date!.Value;
        attendance.CheckIn = dto.CheckIn!.Value;
        attendance.CheckOut = dto.CheckOut;
        attendance.Status = GetStatus(dto.CheckIn!.Value);
        attendance.Notes = string.IsNullOrWhiteSpace(dto.Notes) ? null : dto.Notes.Trim();

        await _repository.UpdateAsync();
        return Result<AttendanceResponseDto>.Ok(ToDto(attendance));
    }

    public async Task<Result<bool>> DeleteAsync(Guid uuid)
    {
        var attendance = await _repository.GetByUuidAsync(uuid);
        if (attendance is null) return Result<bool>.NotFound("Registro de asistencia no encontrado");

        await _repository.DeleteAsync(attendance);
        return Result<bool>.Ok(true);
    }

    // Reglas de negocio de las horas y la fecha
    private static string? ValidateTimes(AttendanceRequestDto dto)
    {
        if (dto.Date!.Value > DateOnly.FromDateTime(DateTime.Now))
            return "No se puede registrar asistencia en una fecha futura";
        if (dto.CheckOut is not null && dto.CheckOut <= dto.CheckIn)
            return "La hora de salida debe ser posterior a la hora de entrada";
        return null;
    }

    // Tarde si entra después de la hora de entrada + tolerancia
    private string GetStatus(TimeOnly checkIn) =>
        checkIn > _startTime.AddMinutes(_toleranceMinutes) ? "Tarde" : "Presente";

    private static AttendanceResponseDto ToDto(Attendance a) => new()
    {
        Uuid = a.Uuid,
        EmployeeUuid = a.Employee.Uuid,
        EmployeeCode = a.Employee.Code,
        EmployeeName = $"{a.Employee.FirstName} {a.Employee.LastName}",
        DepartmentName = a.Employee.Department.Name,
        Date = a.Date,
        CheckIn = a.CheckIn,
        CheckOut = a.CheckOut,
        Status = a.Status,
        HoursWorked = a.CheckOut is null ? null : Math.Round((a.CheckOut.Value - a.CheckIn).TotalHours, 2),
        Notes = a.Notes,
    };
}
