using EnviosRapidosGT.Api.Controllers;
using EnviosRapidosGT.Api.DTOs;
using EnviosRapidosGT.Api.Models;
using EnviosRapidosGT.Api.Tests.TestHelpers;
using Microsoft.AspNetCore.Mvc;

namespace EnviosRapidosGT.Api.Tests;

public class ClientesControllerTests
{
    [Fact]
    public async Task Crear_GuardaClienteYRetornaCreated()
    {
        using var db = new TestDatabase();
        var controller = new ClientesController(db.Context);

        var dto = new CrearClienteDto
        {
            Nombre = "  Maria Lopez  ",
            Telefono = "55555555",
            Direccion = "Jalapa",
            Nit = "1234567-9",
            TipoCliente = "Remitente"
        };

        var result = await controller.Crear(dto);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        var cliente = Assert.IsType<Cliente>(created.Value);
        Assert.Equal("Maria Lopez", cliente.Nombre);
        Assert.Equal("Remitente", cliente.TipoCliente);
        Assert.Equal(1, db.Context.Clientes.Count());
    }

    [Fact]
    public async Task Listar_RetornaClientesOrdenadosPorIdDescendente()
    {
        using var db = new TestDatabase();
        await db.CrearClientesAsync();
        var controller = new ClientesController(db.Context);

        var result = await controller.Listar();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var clientes = Assert.IsAssignableFrom<IEnumerable<Cliente>>(ok.Value).ToList();
        Assert.Equal(2, clientes.Count);
        Assert.True(clientes[0].Id > clientes[1].Id);
    }
}
