using Backend.Modules.Employees.Entities;

namespace Backend.Modules.Attendances.Entities;

public class Attendance
{
    public int Id { get; set; }
    public Guid Uuid { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly CheckIn { get; set; }
    public TimeOnly? CheckOut { get; set; }
    public required string Status { get; set; } // "Presente" o "Tarde"
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Llave foránea: cada asistencia pertenece a un empleado
    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;
}
