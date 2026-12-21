using Backend.Modules.Attendances.Entities;
using Backend.Modules.Departments.Entities;

namespace Backend.Modules.Employees.Entities;

public class Employee
{
    public int Id { get; set; }
    public Guid Uuid { get; set; }
    public required string Code { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public string? Phone { get; set; }
    public required string Position { get; set; }
    public DateOnly HireDate { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Llave foránea: cada empleado pertenece a un departamento
    public int DepartmentId { get; set; }
    public Department Department { get; set; } = null!;

    // Relación 1 a muchos: un empleado tiene muchos registros de asistencia
    public List<Attendance> Attendances { get; set; } = [];
}
