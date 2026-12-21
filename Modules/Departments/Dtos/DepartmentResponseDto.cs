namespace Backend.Modules.Departments.Dtos;

public class DepartmentResponseDto
{
    public Guid Uuid { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public int EmployeesCount { get; set; }
    public DateTime CreatedAt { get; set; }
}
