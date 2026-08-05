using System.ComponentModel.DataAnnotations;

namespace CitasApp.Models;

public class Medico
{
    public int Id { get; set; }

    [Required]
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;

    [Required]
    public string Especialidad { get; set; } = string.Empty;

    [Required]
    public string NumeroLicencia { get; set; } = string.Empty;
}
