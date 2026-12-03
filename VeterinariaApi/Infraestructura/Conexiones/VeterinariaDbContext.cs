using Microsoft.EntityFrameworkCore;
using VeterinariaApi.Entidades;

namespace VeterinariaApi.Infraestructura.Conexiones
{
    public class VeterinariaDbContext : DbContext
    {
        public VeterinariaDbContext(DbContextOptions<VeterinariaDbContext> options) : base(options)
        {
        }

        public DbSet<Dueno> Duenos => Set<Dueno>();
        public DbSet<Mascota> Mascotas => Set<Mascota>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Dueno>().ToTable("Duenos", "dbo");
            modelBuilder.Entity<Dueno>().HasKey(d => d.IdDueno);

            modelBuilder.Entity<Mascota>().ToTable("Mascotas", "dbo");
            modelBuilder.Entity<Mascota>().HasKey(m => m.IdMascota);
            modelBuilder.Entity<Mascota>()
                .HasOne<Dueno>()
                .WithMany()
                .HasForeignKey(m => m.IdDueno);
        }
    }
}
