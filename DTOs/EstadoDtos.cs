using System.ComponentModel.DataAnnotations;
using EnviosRapidosGT.Api.Models;

namespace EnviosRapidosGT.Api.DTOs;

public class ActualizarEstadoDto
{
    [Required]
    public EstadoEnvio NuevoEstado { get; set; }

    [Required]
    [MaxLength(120)]
    public string Ubicacion { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Notas { get; set; }
}

public class IntentoFallidoDto
{
    [Required]
    [MaxLength(120)]
    public string Ubicacion { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Notas { get; set; }
}
