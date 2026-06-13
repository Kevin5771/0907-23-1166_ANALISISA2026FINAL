using EnviosRapidosGT.Api.Data;
using EnviosRapidosGT.Api.DTOs;
using EnviosRapidosGT.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EnviosRapidosGT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportesController : ControllerBase
{
    private readonly AppDbContext _context;

    public ReportesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("eficiencia")]
    public async Task<ActionResult<ReporteEficienciaDto>> ObtenerEficiencia()
    {
        var total = await _context.Envios.CountAsync();
        var entregados = await _context.Envios.CountAsync(e => e.Estado == EstadoEnvio.Entregado);
        var devueltos = await _context.Envios.CountAsync(e => e.Estado == EstadoEnvio.Devuelto);
        var enDevolucion = await _context.Envios.CountAsync(e => e.Estado == EstadoEnvio.EnDevolucion);
        var conIntentosFallidos = await _context.Envios.CountAsync(e => e.IntentosEntrega > 0);

        var porcentajeEntrega = total == 0
            ? 0.00m
            : Math.Round((decimal)entregados * 100 / total, 2);

        var promedioIntentos = total == 0
            ? 0.00
            : Math.Round(await _context.Envios.AverageAsync(e => (double)e.IntentosEntrega), 2);

        var reporte = new ReporteEficienciaDto
        {
            TotalEnvios = total,
            Entregados = entregados,
            Devueltos = devueltos,
            EnDevolucion = enDevolucion,
            ConIntentosFallidos = conIntentosFallidos,
            PorcentajeEntrega = porcentajeEntrega,
            PromedioIntentos = promedioIntentos
        };

        return Ok(reporte);
    }
}
