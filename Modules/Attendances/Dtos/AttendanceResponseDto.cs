namespace Backend.Modules.Attendances.Dtos;

public class AttendanceResponseDto
{
    public Guid Uuid { get; set; }
    public Guid EmployeeUuid { get; set; }
    public required string EmployeeCode { get; set; }
    public required string EmployeeName { get; set; }
    public required string DepartmentName { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly CheckIn { get; set; }
    public TimeOnly? CheckOut { get; set; }
    public required string Status { get; set; }
    public double? HoursWorked { get; set; }
    public string? Notes { get; set; }
}
