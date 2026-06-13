using EnviosRapidosGT.Api.Controllers;
using EnviosRapidosGT.Api.DTOs;
using EnviosRapidosGT.Api.Models;
using EnviosRapidosGT.Api.Services;
using EnviosRapidosGT.Api.Tests.TestHelpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EnviosRapidosGT.Api.Tests;

public class EnviosControllerTests
{
    [Fact]
    public async Task Crear_ConDatosValidos_CalculaTarifaDescuentoTotalCodigoEHistorial()
    {
        using var db = new TestDatabase();
        var (remitente, destinatario) = await db.CrearClientesAsync();
        var controller = new EnviosController(db.Context, new EnvioRulesService());

        var dto = new CrearEnvioDto
        {
            RemitenteId = remitente.Id,
            DestinatarioId = destinatario.Id,
            PesoKg = 7.50m,
            UbicacionOrigen = "Jalapa",
            UbicacionDestino = "Guatemala",
            Notas = "Paquete de prueba"
        };

        var result = await controller.Crear(dto);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        var envio = Assert.IsType<Envio>(created.Value);
        Assert.Equal(75.00m, envio.TarifaBase);
        Assert.Equal(3.75m, envio.DescuentoNit);
        Assert.Equal(71.25m, envio.TotalPagar);
        Assert.Equal(EstadoEnvio.Registrado, envio.Estado);
        Assert.StartsWith($"ENV-{DateTime.UtcNow:yyyyMMdd}-", envio.CodigoRastreo);
        Assert.Single(envio.Historial);
        Assert.Equal("Jalapa", envio.UbicacionActual);
    }

    [Fact]
    public async Task Crear_CuandoRemitenteNoExiste_RetornaNotFound()
    {
        using var db = new TestDatabase();
        var (_, destinatario) = await db.CrearClientesAsync();
        var controller = new EnviosController(db.Context, new EnvioRulesService());

        var dto = new CrearEnvioDto
        {
            RemitenteId = 999,
            DestinatarioId = destinatario.Id,
            PesoKg = 2.00m,
            UbicacionOrigen = "Jalapa",
            UbicacionDestino = "Guatemala"
        };

        var result = await controller.Crear(dto);

        Assert.IsType<NotFoundObjectResult>(result.Result);
    }

    [Fact]
    public async Task ActualizarEstado_CuandoTransicionEsPermitida_CambiaEstadoYRegistraHistorial()
    {
        using var db = new TestDatabase();
        var envio = await db.CrearEnvioAsync(EstadoEnvio.Registrado);
        var controller = new EnviosController(db.Context, new EnvioRulesService());

        var dto = new ActualizarEstadoDto
        {
            NuevoEstado = EstadoEnvio.EnTransito,
            Ubicacion = "Oficina Jalapa",
            Notas = "Sale de oficina origen"
        };

        var result = await controller.ActualizarEstado(envio.Id, dto);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var actualizado = Assert.IsType<Envio>(ok.Value);
        Assert.Equal(EstadoEnvio.EnTransito, actualizado.Estado);
        Assert.Equal("Oficina Jalapa", actualizado.UbicacionActual);
        Assert.Equal(2, await db.Context.HistorialEstados.CountAsync(h => h.EnvioId == envio.Id));
    }

    [Fact]
    public async Task ActualizarEstado_CuandoTransicionNoEsPermitida_RetornaBadRequestYSinCambiarEstado()
    {
        using var db = new TestDatabase();
        var envio = await db.CrearEnvioAsync(EstadoEnvio.Registrado);
        var controller = new EnviosController(db.Context, new EnvioRulesService());

        var dto = new ActualizarEstadoDto
        {
            NuevoEstado = EstadoEnvio.Entregado,
            Ubicacion = "Guatemala"
        };

        var result = await controller.ActualizarEstado(envio.Id, dto);

        Assert.IsType<BadRequestObjectResult>(result.Result);
        var envioDb = await db.Context.Envios.FindAsync(envio.Id);
        Assert.NotNull(envioDb);
        Assert.Equal(EstadoEnvio.Registrado, envioDb.Estado);
    }

    [Fact]
    public async Task RegistrarIntentoFallido_CuandoEsTercerIntento_CambiaAutomaticamenteAEnDevolucion()
    {
        using var db = new TestDatabase();
        var envio = await db.CrearEnvioAsync(EstadoEnvio.EnReparto, intentos: 2);
        var controller = new EnviosController(db.Context, new EnvioRulesService());

        var dto = new IntentoFallidoDto
        {
            Ubicacion = "Zona 1 Guatemala",
            Notas = "Cliente no estaba en casa"
        };

        var result = await controller.RegistrarIntentoFallido(envio.Id, dto);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var actualizado = Assert.IsType<Envio>(ok.Value);
        Assert.Equal(3, actualizado.IntentosEntrega);
        Assert.Equal(EstadoEnvio.EnDevolucion, actualizado.Estado);
        Assert.Contains(actualizado.Historial, h => h.EstadoNuevo == EstadoEnvio.EnDevolucion.ToString());
    }

    [Fact]
    public async Task RegistrarIntentoFallido_CuandoNoEstaEnReparto_RetornaBadRequest()
    {
        using var db = new TestDatabase();
        var envio = await db.CrearEnvioAsync(EstadoEnvio.EnTransito);
        var controller = new EnviosController(db.Context, new EnvioRulesService());

        var result = await controller.RegistrarIntentoFallido(envio.Id, new IntentoFallidoDto
        {
            Ubicacion = "Jalapa"
        });

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task ObtenerHistorial_CuandoEnvioExiste_RetornaHistorialOrdenado()
    {
        using var db = new TestDatabase();
        var envio = await db.CrearEnvioAsync(EstadoEnvio.Registrado);
        var controller = new EnviosController(db.Context, new EnvioRulesService());

        await controller.ActualizarEstado(envio.Id, new ActualizarEstadoDto
        {
            NuevoEstado = EstadoEnvio.EnTransito,
            Ubicacion = "Oficina Jalapa"
        });

        var result = await controller.ObtenerHistorial(envio.Id);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var historial = Assert.IsAssignableFrom<IEnumerable<HistorialEstado>>(ok.Value).ToList();
        Assert.Equal(2, historial.Count);
        Assert.Equal(EstadoEnvio.Registrado.ToString(), historial[0].EstadoNuevo);
        Assert.Equal(EstadoEnvio.EnTransito.ToString(), historial[1].EstadoNuevo);
    }
}
