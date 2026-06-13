using EnviosRapidosGT.Api.Data;
using EnviosRapidosGT.Api.DTOs;
using EnviosRapidosGT.Api.Models;
using EnviosRapidosGT.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EnviosRapidosGT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnviosController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly EnvioRulesService _rules;

    public EnviosController(AppDbContext context, EnvioRulesService rules)
    {
        _context = context;
        _rules = rules;
    }

    [HttpPost]
    public async Task<ActionResult<Envio>> Crear(CrearEnvioDto dto)
    {
        var remitente = await _context.Clientes.FindAsync(dto.RemitenteId);
        if (remitente is null)
        {
            return NotFound(new { mensaje = "Remitente no encontrado." });
        }

        var destinatario = await _context.Clientes.FindAsync(dto.DestinatarioId);
        if (destinatario is null)
        {
            return NotFound(new { mensaje = "Destinatario no encontrado." });
        }

        var fecha = DateTime.UtcNow;
        var inicioDia = fecha.Date;
        var finDia = inicioDia.AddDays(1);
        var correlativo = await _context.Envios
            .CountAsync(e => e.FechaCreacion >= inicioDia && e.FechaCreacion < finDia) + 1;

        var tarifaBase = _rules.CalcularTarifa(dto.PesoKg);
        var tieneNitValido = _rules.NitValido(remitente.Nit) || _rules.NitValido(destinatario.Nit);
        var descuento = _rules.CalcularDescuento(tarifaBase, tieneNitValido);

        var envio = new Envio
        {
            CodigoRastreo = _rules.GenerarCodigoRastreo(fecha, correlativo),
            RemitenteId = dto.RemitenteId,
            DestinatarioId = dto.DestinatarioId,
            PesoKg = dto.PesoKg,
            TarifaBase = tarifaBase,
            DescuentoNit = descuento,
            TotalPagar = tarifaBase - descuento,
            Estado = EstadoEnvio.Registrado,
            IntentosEntrega = 0,
            UbicacionOrigen = dto.UbicacionOrigen.Trim(),
            UbicacionDestino = dto.UbicacionDestino.Trim(),
            UbicacionActual = dto.UbicacionOrigen.Trim(),
            Notas = dto.Notas,
            FechaCreacion = fecha,
            FechaActualizacion = fecha,
            Historial = new List<HistorialEstado>
            {
                new()
                {
                    EstadoAnterior = null,
                    EstadoNuevo = EstadoEnvio.Registrado.ToString(),
                    Ubicacion = dto.UbicacionOrigen.Trim(),
                    Timestamp = fecha,
                    Notas = "Envío registrado automáticamente."
                }
            }
        };

        _context.Envios.Add(envio);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(ObtenerPorId), new { id = envio.Id }, envio);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Envio>>> Listar()
    {
        var envios = await _context.Envios
            .Include(e => e.Remitente)
            .Include(e => e.Destinatario)
            .OrderByDescending(e => e.Id)
            .ToListAsync();

        return Ok(envios);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Envio>> ObtenerPorId(int id)
    {
        var envio = await _context.Envios
            .Include(e => e.Remitente)
            .Include(e => e.Destinatario)
            .Include(e => e.Historial.OrderBy(h => h.Timestamp))
            .FirstOrDefaultAsync(e => e.Id == id);

        if (envio is null)
        {
            return NotFound(new { mensaje = "Envío no encontrado." });
        }

        return Ok(envio);
    }

    [HttpGet("rastreo/{codigo}")]
    public async Task<ActionResult<Envio>> BuscarPorCodigo(string codigo)
    {
        var envio = await _context.Envios
            .Include(e => e.Remitente)
            .Include(e => e.Destinatario)
            .Include(e => e.Historial.OrderBy(h => h.Timestamp))
            .FirstOrDefaultAsync(e => e.CodigoRastreo == codigo);

        if (envio is null)
        {
            return NotFound(new { mensaje = "No existe un envío con ese código de rastreo." });
        }

        return Ok(envio);
    }

    [HttpPut("{id:int}/estado")]
    public async Task<ActionResult<Envio>> ActualizarEstado(int id, ActualizarEstadoDto dto)
    {
        var envio = await _context.Envios
            .Include(e => e.Historial)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (envio is null)
        {
            return NotFound(new { mensaje = "Envío no encontrado." });
        }

        if (!_rules.TransicionPermitida(envio.Estado, dto.NuevoEstado))
        {
            return BadRequest(new
            {
                mensaje = "Cambio de estado no permitido.",
                estadoActual = envio.Estado.ToString(),
                estadoSolicitado = dto.NuevoEstado.ToString(),
                flujoPermitido = "Registrado -> EnTransito -> EnReparto -> Entregado | EnReparto -> EnDevolucion -> Devuelto"
            });
        }

        var fecha = DateTime.UtcNow;
        var estadoAnterior = envio.Estado;

        envio.Estado = dto.NuevoEstado;
        envio.UbicacionActual = dto.Ubicacion.Trim();
        envio.FechaActualizacion = fecha;

        envio.Historial.Add(new HistorialEstado
        {
            EstadoAnterior = estadoAnterior.ToString(),
            EstadoNuevo = dto.NuevoEstado.ToString(),
            Ubicacion = dto.Ubicacion.Trim(),
            Timestamp = fecha,
            Notas = dto.Notas
        });

        await _context.SaveChangesAsync();

        return Ok(envio);
    }

    [HttpPost("{id:int}/intento-fallido")]
    public async Task<ActionResult<Envio>> RegistrarIntentoFallido(int id, IntentoFallidoDto dto)
    {
        var envio = await _context.Envios
            .Include(e => e.Historial)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (envio is null)
        {
            return NotFound(new { mensaje = "Envío no encontrado." });
        }

        if (envio.Estado is EstadoEnvio.Entregado or EstadoEnvio.Devuelto)
        {
            return BadRequest(new { mensaje = "No se pueden registrar intentos fallidos en un envío finalizado." });
        }

        if (envio.Estado != EstadoEnvio.EnReparto)
        {
            return BadRequest(new { mensaje = "Los intentos fallidos solo se registran cuando el envío está EnReparto." });
        }

        var fecha = DateTime.UtcNow;
        envio.IntentosEntrega++;
        envio.UbicacionActual = dto.Ubicacion.Trim();
        envio.FechaActualizacion = fecha;

        if (envio.IntentosEntrega >= 3)
        {
            var estadoAnterior = envio.Estado;
            envio.Estado = EstadoEnvio.EnDevolucion;

            envio.Historial.Add(new HistorialEstado
            {
                EstadoAnterior = estadoAnterior.ToString(),
                EstadoNuevo = EstadoEnvio.EnDevolucion.ToString(),
                Ubicacion = dto.Ubicacion.Trim(),
                Timestamp = fecha,
                Notas = dto.Notas ?? "Tercer intento fallido. El envío pasa automáticamente a EnDevolucion."
            });
        }
        else
        {
            envio.Historial.Add(new HistorialEstado
            {
                EstadoAnterior = envio.Estado.ToString(),
                EstadoNuevo = envio.Estado.ToString(),
                Ubicacion = dto.Ubicacion.Trim(),
                Timestamp = fecha,
                Notas = dto.Notas ?? $"Intento fallido número {envio.IntentosEntrega}."
            });
        }

        await _context.SaveChangesAsync();

        return Ok(envio);
    }

    [HttpGet("{id:int}/historial")]
    public async Task<ActionResult<IEnumerable<HistorialEstado>>> ObtenerHistorial(int id)
    {
        var existeEnvio = await _context.Envios.AnyAsync(e => e.Id == id);
        if (!existeEnvio)
        {
            return NotFound(new { mensaje = "Envío no encontrado." });
        }

        var historial = await _context.HistorialEstados
            .Where(h => h.EnvioId == id)
            .OrderBy(h => h.Timestamp)
            .ToListAsync();

        return Ok(historial);
    }
}
