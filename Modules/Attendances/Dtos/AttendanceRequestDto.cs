using System.ComponentModel.DataAnnotations;

namespace Backend.Modules.Attendances.Dtos;

public class AttendanceRequestDto
{
    [Required(ErrorMessage = "El empleado es requerido")]
    public Guid? EmployeeUuid { get; set; }

    [Required(ErrorMessage = "La fecha es requerida")]
    public DateOnly? Date { get; set; }

    [Required(ErrorMessage = "La hora de entrada es requerida")]
    public TimeOnly? CheckIn { get; set; }

    public TimeOnly? CheckOut { get; set; }

    [MaxLength(250, ErrorMessage = "Las notas no deben superar los 250 caracteres")]
    public string? Notes { get; set; }
}
