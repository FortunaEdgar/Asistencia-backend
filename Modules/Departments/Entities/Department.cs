using Backend.Modules.Employees.Entities;

namespace Backend.Modules.Departments.Entities;

public class Department
{
    public int Id { get; set; }
    public Guid Uuid { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Relación 1 a muchos: un departamento tiene muchos empleados
    public List<Employee> Employees { get; set; } = [];
}
