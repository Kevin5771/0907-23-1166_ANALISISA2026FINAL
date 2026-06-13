namespace EnviosRapidosGT.Api.DTOs;

public class ReporteEficienciaDto
{
    public int TotalEnvios { get; set; }
    public int Entregados { get; set; }
    public int Devueltos { get; set; }
    public int EnDevolucion { get; set; }
    public int ConIntentosFallidos { get; set; }
    public decimal PorcentajeEntrega { get; set; }
    public double PromedioIntentos { get; set; }
}
