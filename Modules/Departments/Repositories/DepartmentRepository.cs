using Backend.Data;
using Backend.Modules.Departments.Entities;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Departments.Repositories;

public class DepartmentRepository(AppDbContext context)
{
    private readonly AppDbContext _context = context;

    public Task<List<Department>> GetAllAsync() =>
        _context.Departments
            .Include(d => d.Employees)
            .OrderBy(d => d.Name)
            .ToListAsync();

    public Task<Department?> GetByUuidAsync(Guid uuid) =>
        _context.Departments
            .Include(d => d.Employees)
            .FirstOrDefaultAsync(d => d.Uuid == uuid);

    // Revisa si ya existe otro departamento con ese nombre (sin importar mayúsculas)
    public Task<bool> NameExistsAsync(string name, int? excludeId = null) =>
        _context.Departments.AnyAsync(d =>
            d.Name.ToLower() == name.ToLower() && (excludeId == null || d.Id != excludeId));

    public async Task CreateAsync(Department department)
    {
        _context.Departments.Add(department);
        await _context.SaveChangesAsync();
    }

    public Task UpdateAsync() => _context.SaveChangesAsync();

    public async Task DeleteAsync(Department department)
    {
        _context.Departments.Remove(department);
        await _context.SaveChangesAsync();
    }
}
