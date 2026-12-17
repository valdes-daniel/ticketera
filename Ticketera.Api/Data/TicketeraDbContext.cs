using Microsoft.EntityFrameworkCore;
using Ticketera.Api.Data.Entities;

namespace Ticketera.Api.Data;

public class TicketeraDbContext(DbContextOptions<TicketeraDbContext> options) : DbContext(options)
{
    public DbSet<Area> Areas => Set<Area>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Prioridad> Prioridades => Set<Prioridad>();
    public DbSet<Estado> Estados => Set<Estado>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<Comentario> Comentarios => Set<Comentario>();
    public DbSet<HistorialTicket> HistorialTickets => Set<HistorialTicket>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Prioridad>().Property(p => p.Id).ValueGeneratedNever();
        modelBuilder.Entity<Estado>().Property(e => e.Id).ValueGeneratedNever();

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasOne(t => t.Solicitante)
                  .WithMany()
                  .HasForeignKey(t => t.SolicitanteId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(t => t.Agente)
                  .WithMany()
                  .HasForeignKey(t => t.AgenteId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
