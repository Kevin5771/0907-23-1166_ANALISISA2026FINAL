using System.ComponentModel.DataAnnotations;

namespace EnviosRapidosGT.Api.Models;

public class Envio
{
    public int Id { get; set; }

    [Required]
    [MaxLength(30)]
    public string CodigoRastreo { get; set; } = string.Empty;

    public int RemitenteId { get; set; }
    public Cliente? Remitente { get; set; }

    public int DestinatarioId { get; set; }
    public Cliente? Destinatario { get; set; }

    public decimal PesoKg { get; set; }
    public decimal TarifaBase { get; set; }
    public decimal DescuentoNit { get; set; }
    public decimal TotalPagar { get; set; }

    public EstadoEnvio Estado { get; set; } = EstadoEnvio.Registrado;
    public int IntentosEntrega { get; set; } = 0;

    [MaxLength(120)]
    public string UbicacionOrigen { get; set; } = string.Empty;

    [MaxLength(120)]
    public string UbicacionDestino { get; set; } = string.Empty;

    [MaxLength(120)]
    public string UbicacionActual { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Notas { get; set; }

    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public DateTime FechaActualizacion { get; set; } = DateTime.UtcNow;

    public List<HistorialEstado> Historial { get; set; } = new();
}
