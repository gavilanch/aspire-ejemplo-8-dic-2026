using Microsoft.EntityFrameworkCore;
using WebAPI.Entidades;

namespace WebAPI.Datos
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        protected ApplicationDbContext()
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Persona>(entidad =>
            {
                entidad.HasData(new Persona { Id = 1, Nombre = "Felipe" }, new Persona { Id = 2, Nombre = "Claudia" });
            });
        }

        public DbSet<Persona> Personas { get; set; }
    }
}
