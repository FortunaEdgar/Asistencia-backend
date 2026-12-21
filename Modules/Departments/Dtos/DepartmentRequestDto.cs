using System.ComponentModel.DataAnnotations;

namespace Backend.Modules.Departments.Dtos;

public class DepartmentRequestDto
{
    [Required(ErrorMessage = "El nombre es requerido")]
    [MinLength(2, ErrorMessage = "El nombre debe tener al menos 2 caracteres")]
    [MaxLength(100, ErrorMessage = "El nombre no debe superar los 100 caracteres")]
    public required string Name { get; set; }

    [MaxLength(250, ErrorMessage = "La descripción no debe superar los 250 caracteres")]
    public string? Description { get; set; }
}
