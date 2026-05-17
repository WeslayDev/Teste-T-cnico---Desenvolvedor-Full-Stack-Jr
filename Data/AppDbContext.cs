using Microsoft.EntityFrameworkCore;
using ReservaDeSalaAPI.Models;
using System.Reflection.Emit;

namespace ReservaDeSalaAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Sala> Salas { get; set; }
        public DbSet<Reserva> Reservas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Sala>()
                .HasMany(s => s.Reservas)
                .WithOne(r => r.Sala)
                .HasForeignKey(r => r.SalaId)
                .OnDelete(DeleteBehavior.Cascade);

            base.OnModelCreating(modelBuilder);
        }
    }
}