using System.ComponentModel.DataAnnotations;

namespace Backend.Modules.Employees.Dtos;

public class EmployeeRequestDto
{
    [Required(ErrorMessage = "El código es requerido")]
    [MaxLength(20, ErrorMessage = "El código no debe superar los 20 caracteres")]
    public required string Code { get; set; }

    [Required(ErrorMessage = "El nombre es requerido")]
    [MinLength(2, ErrorMessage = "El nombre debe tener al menos 2 caracteres")]
    [MaxLength(80, ErrorMessage = "El nombre no debe superar los 80 caracteres")]
    public required string FirstName { get; set; }

    [Required(ErrorMessage = "El apellido es requerido")]
    [MinLength(2, ErrorMessage = "El apellido debe tener al menos 2 caracteres")]
    [MaxLength(80, ErrorMessage = "El apellido no debe superar los 80 caracteres")]
    public required string LastName { get; set; }

    [Required(ErrorMessage = "El email es requerido")]
    [EmailAddress(ErrorMessage = "Debe proporcionar un email válido")]
    [MaxLength(150, ErrorMessage = "El email no debe superar los 150 caracteres")]
    public required string Email { get; set; }

    [MaxLength(20, ErrorMessage = "El teléfono no debe superar los 20 caracteres")]
    public string? Phone { get; set; }

    [Required(ErrorMessage = "El cargo es requerido")]
    [MaxLength(80, ErrorMessage = "El cargo no debe superar los 80 caracteres")]
    public required string Position { get; set; }

    [Required(ErrorMessage = "La fecha de ingreso es requerida")]
    public DateOnly? HireDate { get; set; }

    public bool IsActive { get; set; } = true;

    [Required(ErrorMessage = "El departamento es requerido")]
    public Guid? DepartmentUuid { get; set; }
}
