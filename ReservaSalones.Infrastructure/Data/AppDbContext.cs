using Microsoft.EntityFrameworkCore;
using ReservaSalones.Domain.Entities;

namespace ReservaSalones.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public DbSet<Salon> Salones => Set<Salon>();
    public DbSet<Reserva> Reservas => Set<Reserva>();
    public DbSet<Cliente> Clientes => Set<Cliente>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Salon>().HasData(
            new Salon { Id = 1, Nombre = "Salon Azul" },
            new Salon { Id = 2, Nombre = "Salon Verde" },
            new Salon { Id = 3, Nombre = "Salon Rojo" }
        );
    }
}