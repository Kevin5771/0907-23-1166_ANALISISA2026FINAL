using System.ComponentModel.DataAnnotations;

namespace EnviosRapidosGT.Api.Models;

public class Cliente
{
    public int Id { get; set; }

    [Required]
    [MaxLength(120)]
    public string Nombre { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Telefono { get; set; }

    [MaxLength(200)]
    public string? Direccion { get; set; }

    [MaxLength(20)]
    public string? Nit { get; set; }

    [MaxLength(30)]
    public string TipoCliente { get; set; } = "General";

    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

    public List<Envio> EnviosComoRemitente { get; set; } = new();
    public List<Envio> EnviosComoDestinatario { get; set; } = new();
}
