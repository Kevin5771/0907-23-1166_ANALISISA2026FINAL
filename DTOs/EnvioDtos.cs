using System.ComponentModel.DataAnnotations;

namespace EnviosRapidosGT.Api.DTOs;

public class CrearEnvioDto
{
    [Required]
    public int RemitenteId { get; set; }

    [Required]
    public int DestinatarioId { get; set; }

    [Range(0.01, 9999)]
    public decimal PesoKg { get; set; }

    [Required]
    [MaxLength(120)]
    public string UbicacionOrigen { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string UbicacionDestino { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Notas { get; set; }
}
