using EnviosRapidosGT.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EnviosRapidosGT.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Envio> Envios => Set<Envio>();
    public DbSet<HistorialEstado> HistorialEstados => Set<HistorialEstado>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Envio>()
            .HasIndex(e => e.CodigoRastreo)
            .IsUnique();

        modelBuilder.Entity<Envio>()
            .Property(e => e.Estado)
            .HasConversion<string>()
            .HasMaxLength(30);

        modelBuilder.Entity<Envio>()
            .Property(e => e.PesoKg)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Envio>()
            .Property(e => e.TarifaBase)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Envio>()
            .Property(e => e.DescuentoNit)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Envio>()
            .Property(e => e.TotalPagar)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Envio>()
            .HasOne(e => e.Remitente)
            .WithMany(c => c.EnviosComoRemitente)
            .HasForeignKey(e => e.RemitenteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Envio>()
            .HasOne(e => e.Destinatario)
            .WithMany(c => c.EnviosComoDestinatario)
            .HasForeignKey(e => e.DestinatarioId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<HistorialEstado>()
            .HasOne(h => h.Envio)
            .WithMany(e => e.Historial)
            .HasForeignKey(h => h.EnvioId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
