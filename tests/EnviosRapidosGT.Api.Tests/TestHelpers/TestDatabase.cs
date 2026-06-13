using EnviosRapidosGT.Api.Data;
using EnviosRapidosGT.Api.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace EnviosRapidosGT.Api.Tests.TestHelpers;

public sealed class TestDatabase : IDisposable
{
    private readonly SqliteConnection _connection;

    public TestDatabase()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        Context = new AppDbContext(options);
        Context.Database.EnsureCreated();
    }

    public AppDbContext Context { get; }

    public async Task<(Cliente Remitente, Cliente Destinatario)> CrearClientesAsync(
        string nitRemitente = "1234567-9",
        string nitDestinatario = "CF")
    {
        var remitente = new Cliente
        {
            Nombre = "Kevin Gutierrez",
            Telefono = "55555555",
            Direccion = "Jalapa",
            Nit = nitRemitente,
            TipoCliente = "Remitente"
        };

        var destinatario = new Cliente
        {
            Nombre = "Juan Lechuga",
            Telefono = "44444444",
            Direccion = "Guatemala",
            Nit = nitDestinatario,
            TipoCliente = "Destinatario"
        };

        Context.Clientes.AddRange(remitente, destinatario);
        await Context.SaveChangesAsync();

        return (remitente, destinatario);
    }

    public async Task<Envio> CrearEnvioAsync(
        EstadoEnvio estado = EstadoEnvio.Registrado,
        int intentos = 0,
        decimal pesoKg = 2.50m)
    {
        var (remitente, destinatario) = await CrearClientesAsync();

        var fecha = DateTime.UtcNow;

        // Esto evita que se repita el CodigoRastreo en las pruebas
        var correlativo = await Context.Envios.CountAsync() + 1;
        var codigoRastreo = $"ENV-{fecha:yyyyMMdd}-{correlativo:0000}";

        var envio = new Envio
        {
            CodigoRastreo = codigoRastreo,
            RemitenteId = remitente.Id,
            DestinatarioId = destinatario.Id,
            PesoKg = pesoKg,
            TarifaBase = 45.00m,
            DescuentoNit = 2.25m,
            TotalPagar = 42.75m,
            Estado = estado,
            IntentosEntrega = intentos,
            UbicacionOrigen = "Jalapa",
            UbicacionDestino = "Guatemala",
            UbicacionActual = "Jalapa",
            FechaCreacion = fecha,
            FechaActualizacion = fecha,
            Historial = new List<HistorialEstado>
            {
                new()
                {
                    EstadoAnterior = null,
                    EstadoNuevo = estado.ToString(),
                    Ubicacion = "Jalapa",
                    Timestamp = fecha,
                    Notas = "Registro de prueba."
                }
            }
        };

        Context.Envios.Add(envio);
        await Context.SaveChangesAsync();

        return envio;
    }

    public void Dispose()
    {
        Context.Dispose();
        _connection.Dispose();
    }
}