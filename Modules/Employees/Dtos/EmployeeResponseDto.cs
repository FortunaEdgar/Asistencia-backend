namespace Backend.Modules.Employees.Dtos;

public class EmployeeResponseDto
{
    public Guid Uuid { get; set; }
    public required string Code { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string FullName { get; set; }
    public required string Email { get; set; }
    public string? Phone { get; set; }
    public required string Position { get; set; }
    public DateOnly HireDate { get; set; }
    public bool IsActive { get; set; }
    public Guid DepartmentUuid { get; set; }
    public required string DepartmentName { get; set; }
}
