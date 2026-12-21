using Backend.Data;
using Backend.Modules.Employees.Entities;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Employees.Repositories;

public class EmployeeRepository(AppDbContext context)
{
    private readonly AppDbContext _context = context;

    // Lista con filtros opcionales: por departamento y por texto (nombre, código o email)
    public Task<List<Employee>> GetAllAsync(Guid? departmentUuid, string? search)
    {
        var query = _context.Employees.Include(e => e.Department).AsQueryable();

        if (departmentUuid is not null)
            query = query.Where(e => e.Department.Uuid == departmentUuid);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var text = search.Trim().ToLower();
            query = query.Where(e =>
                e.FirstName.ToLower().Contains(text) ||
                e.LastName.ToLower().Contains(text) ||
                e.Code.ToLower().Contains(text) ||
                e.Email.ToLower().Contains(text));
        }

        return query.OrderBy(e => e.LastName).ThenBy(e => e.FirstName).ToListAsync();
    }

    public Task<Employee?> GetByUuidAsync(Guid uuid) =>
        _context.Employees
            .Include(e => e.Department)
            .FirstOrDefaultAsync(e => e.Uuid == uuid);

    public Task<bool> CodeExistsAsync(string code, int? excludeId = null) =>
        _context.Employees.AnyAsync(e =>
            e.Code.ToLower() == code.ToLower() && (excludeId == null || e.Id != excludeId));

    public Task<bool> EmailExistsAsync(string email, int? excludeId = null) =>
        _context.Employees.AnyAsync(e =>
            e.Email == email && (excludeId == null || e.Id != excludeId));

    public async Task CreateAsync(Employee employee)
    {
        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();
    }

    public Task UpdateAsync() => _context.SaveChangesAsync();

    public async Task DeleteAsync(Employee employee)
    {
        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();
    }
}
