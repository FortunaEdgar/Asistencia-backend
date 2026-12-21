using Backend.Data;
using Backend.Modules.Attendances.Entities;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Attendances.Repositories;

public class AttendanceRepository(AppDbContext context)
{
    private readonly AppDbContext _context = context;

    // Lista con filtros opcionales: por fecha y por empleado
    public Task<List<Attendance>> GetAllAsync(DateOnly? date, Guid? employeeUuid)
    {
        var query = _context.Attendances
            .Include(a => a.Employee)
            .ThenInclude(e => e.Department)
            .AsQueryable();

        if (date is not null) query = query.Where(a => a.Date == date);
        if (employeeUuid is not null) query = query.Where(a => a.Employee.Uuid == employeeUuid);

        return query
            .OrderByDescending(a => a.Date)
            .ThenBy(a => a.CheckIn)
            .ToListAsync();
    }

    public Task<Attendance?> GetByUuidAsync(Guid uuid) =>
        _context.Attendances
            .Include(a => a.Employee)
            .ThenInclude(e => e.Department)
            .FirstOrDefaultAsync(a => a.Uuid == uuid);

    // Un empleado solo puede tener un registro de asistencia por día
    public Task<bool> ExistsForDayAsync(int employeeId, DateOnly date, int? excludeId = null) =>
        _context.Attendances.AnyAsync(a =>
            a.EmployeeId == employeeId && a.Date == date && (excludeId == null || a.Id != excludeId));

    public async Task CreateAsync(Attendance attendance)
    {
        _context.Attendances.Add(attendance);
        await _context.SaveChangesAsync();
    }

    public Task UpdateAsync() => _context.SaveChangesAsync();

    public async Task DeleteAsync(Attendance attendance)
    {
        _context.Attendances.Remove(attendance);
        await _context.SaveChangesAsync();
    }
}
