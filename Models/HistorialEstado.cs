using System.ComponentModel.DataAnnotations;

namespace EnviosRapidosGT.Api.Models;

public class HistorialEstado
{
    public int Id { get; set; }

    public int EnvioId { get; set; }
    public Envio? Envio { get; set; }

    [MaxLength(30)]
    public string? EstadoAnterior { get; set; }

    [Required]
    [MaxLength(30)]
    public string EstadoNuevo { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string Ubicacion { get; set; } = string.Empty;

    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    [MaxLength(300)]
    public string? Notas { get; set; }
}
