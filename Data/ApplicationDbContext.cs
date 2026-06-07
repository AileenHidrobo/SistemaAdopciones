using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SistemaAdopciones.Models;

namespace SistemaAdopciones.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Mascota> Mascotas { get; set; }

        public DbSet<Adoptante> Adoptantes { get; set; }

        public DbSet<Solicitud> Solicitudes { get; set; }

        public DbSet<Refugio> Refugios { get; set; }

        public DbSet<Seguimiento> Seguimientos { get; set; }
    }
}