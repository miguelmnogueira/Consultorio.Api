using Consultorio.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Consultorio.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Paciente> Pacientes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Paciente>()
                .HasIndex(p => p.Cpf)
                .IsUnique();

            modelBuilder.Entity<Paciente>()
                .HasIndex(p => p.Email)
                .IsUnique();
        }
    }
}
