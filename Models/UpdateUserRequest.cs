using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Models;

/// <summary>
/// DTO para actualizar un usuario. Todos los campos son opcionales.
/// </summary>
public class UpdateUserRequest
{
    [MinLength(2, ErrorMessage = "El nombre debe tener al menos 2 caracteres")]
    [MaxLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres")]
    public string? Name { get; set; }

    [EmailAddress(ErrorMessage = "El formato del email no es válido")]
    public string? Email { get; set; }

    [Range(0, 120, ErrorMessage = "La edad debe estar entre 0 y 120")]
    public int? Age { get; set; }

    [RegularExpression("^(admin|user|moderator)$",
        ErrorMessage = "El rol debe ser: admin, user o moderator")]
    public string? Role { get; set; }
}
