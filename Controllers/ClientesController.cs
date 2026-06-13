using EnviosRapidosGT.Api.Data;
using EnviosRapidosGT.Api.DTOs;
using EnviosRapidosGT.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EnviosRapidosGT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly AppDbContext _context;

    public ClientesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<Cliente>> Crear(CrearClienteDto dto)
    {
        var cliente = new Cliente
        {
            Nombre = dto.Nombre.Trim(),
            Telefono = dto.Telefono,
            Direccion = dto.Direccion,
            Nit = dto.Nit,
            TipoCliente = string.IsNullOrWhiteSpace(dto.TipoCliente) ? "General" : dto.TipoCliente.Trim(),
            FechaRegistro = DateTime.UtcNow
        };

        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(ObtenerPorId), new { id = cliente.Id }, cliente);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Cliente>>> Listar()
    {
        var clientes = await _context.Clientes
            .OrderByDescending(c => c.Id)
            .ToListAsync();

        return Ok(clientes);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Cliente>> ObtenerPorId(int id)
    {
        var cliente = await _context.Clientes.FindAsync(id);

        if (cliente is null)
        {
            return NotFound(new { mensaje = "Cliente no encontrado." });
        }

        return Ok(cliente);
    }
}
