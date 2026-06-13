using EnviosRapidosGT.Api.Controllers;
using EnviosRapidosGT.Api.DTOs;
using EnviosRapidosGT.Api.Models;
using EnviosRapidosGT.Api.Tests.TestHelpers;
using Microsoft.AspNetCore.Mvc;

namespace EnviosRapidosGT.Api.Tests;

public class ReportesControllerTests
{
    [Fact]
    public async Task ObtenerEficiencia_CalculaMetricasCorrectamente()
    {
        using var db = new TestDatabase();

        var envioEntregado = await db.CrearEnvioAsync(EstadoEnvio.Entregado, intentos: 0);
        var envioDevuelto = await db.CrearEnvioAsync(EstadoEnvio.Devuelto, intentos: 1);
        var envioEnDevolucion = await db.CrearEnvioAsync(EstadoEnvio.EnDevolucion, intentos: 3);

        envioEntregado.CodigoRastreo = "ENV-20260613-0001";
        envioDevuelto.CodigoRastreo = "ENV-20260613-0002";
        envioEnDevolucion.CodigoRastreo = "ENV-20260613-0003";
        await db.Context.SaveChangesAsync();

        var controller = new ReportesController(db.Context);

        var result = await controller.ObtenerEficiencia();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var reporte = Assert.IsType<ReporteEficienciaDto>(ok.Value);
        Assert.Equal(3, reporte.TotalEnvios);
        Assert.Equal(1, reporte.Entregados);
        Assert.Equal(1, reporte.Devueltos);
        Assert.Equal(1, reporte.EnDevolucion);
        Assert.Equal(2, reporte.ConIntentosFallidos);
        Assert.Equal(33.33m, reporte.PorcentajeEntrega);
        Assert.Equal(1.33, reporte.PromedioIntentos);
    }
}
