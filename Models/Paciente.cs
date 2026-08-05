using System.ComponentModel.DataAnnotations;

namespace CitasApp.Models;

public class Paciente
{
    public int Id { get; set; }

    [Required]
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Telefono { get; set; } = string.Empty;
}
