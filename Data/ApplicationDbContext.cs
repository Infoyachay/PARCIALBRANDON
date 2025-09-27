using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using pc2brandon.Models;

namespace pc2brandon.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Inmueble> Inmuebles { get; set; }
        public DbSet<Visita> Visitas { get; set; }
        public DbSet<Reserva> Reservas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración Inmueble
            modelBuilder.Entity<Inmueble>(entity =>
            {
                entity.HasIndex(e => e.Codigo).IsUnique();
                entity.Property(e => e.Precio).HasColumnType("decimal(18,2)");
                entity.Property(e => e.MetrosCuadrados).HasColumnType("decimal(18,2)");
            });

            // Configuración Visita
            modelBuilder.Entity<Visita>(entity =>
            {
                entity.HasOne(e => e.Inmueble)
                      .WithMany(e => e.Visitas)
                      .HasForeignKey(e => e.InmuebleId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configuración Reserva
            modelBuilder.Entity<Reserva>(entity =>
            {
                entity.HasOne(e => e.Inmueble)
                      .WithMany(e => e.Reservas)
                      .HasForeignKey(e => e.InmuebleId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Semilla de datos
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Inmueble>().HasData(
                new Inmueble
                {
                    Id = 1,
                    Codigo = "DEPT001",
                    Titulo = "Departamento en Miraflores",
                    Imagen = "https://via.placeholder.com/400x300?text=Departamento+Miraflores",
                    Tipo = TipoInmueble.Departamento,
                    Ciudad = "Lima",
                    Direccion = "Av. Larco 1234, Miraflores",
                    Dormitorios = 2,
                    Banos = 2,
                    MetrosCuadrados = 85.5m,
                    Precio = 350000m,
                    Activo = true
                },
                new Inmueble
                {
                    Id = 2,
                    Codigo = "CASA001",
                    Titulo = "Casa en San Borja",
                    Imagen = "https://via.placeholder.com/400x300?text=Casa+San+Borja",
                    Tipo = TipoInmueble.Casa,
                    Ciudad = "Lima",
                    Direccion = "Calle Los Jazmines 567, San Borja",
                    Dormitorios = 3,
                    Banos = 3,
                    MetrosCuadrados = 180m,
                    Precio = 450000m,
                    Activo = true
                },
                new Inmueble
                {
                    Id = 3,
                    Codigo = "OFIC001",
                    Titulo = "Oficina en San Isidro",
                    Imagen = "https://via.placeholder.com/400x300?text=Oficina+San+Isidro",
                    Tipo = TipoInmueble.Oficina,
                    Ciudad = "Lima",
                    Direccion = "Av. El Rosario 890, San Isidro",
                    Dormitorios = 0,
                    Banos = 2,
                    MetrosCuadrados = 120m,
                    Precio = 280000m,
                    Activo = true
                },
                new Inmueble
                {
                    Id = 4,
                    Codigo = "LOCAL001",
                    Titulo = "Local Comercial en Surco",
                    Imagen = "https://via.placeholder.com/400x300?text=Local+Surco",
                    Tipo = TipoInmueble.Local,
                    Ciudad = "Lima",
                    Direccion = "Av. Primavera 123, Surco",
                    Dormitorios = 0,
                    Banos = 1,
                    MetrosCuadrados = 95m,
                    Precio = 220000m,
                    Activo = true
                }
            );
        }
    }
}