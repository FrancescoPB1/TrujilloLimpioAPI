namespace TrujilloLimpioAPI.Data
{
    using Microsoft.EntityFrameworkCore;
    using TrujilloLimpioAPI.Models;

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Rol> Roles { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<TipoIncidencia> TiposIncidencia { get; set; }
        public DbSet<EstadoReporte> EstadosReporte { get; set; }
        public DbSet<Sector> Sectores { get; set; }
        public DbSet<Reporte> Reportes { get; set; }
        public DbSet<HistorialEstado> HistorialEstados { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Datos semilla — Roles
            modelBuilder.Entity<Rol>().HasData(
                new Rol { RolId = 1, Nombre = "Ciudadano" },
                new Rol { RolId = 2, Nombre = "Administrador" }
            );

            // Datos semilla — Estados
            modelBuilder.Entity<EstadoReporte>().HasData(
                new EstadoReporte { EstadoId = 1, Nombre = "Pendiente" },
                new EstadoReporte { EstadoId = 2, Nombre = "En atención" },
                new EstadoReporte { EstadoId = 3, Nombre = "Resuelto" },
                new EstadoReporte { EstadoId = 4, Nombre = "Rechazado" }
            );

            // Datos semilla — Tipos de incidencia
            modelBuilder.Entity<TipoIncidencia>().HasData(
                new TipoIncidencia { TipoId = 1, Nombre = "Basura acumulada", Descripcion = "Acumulación de residuos en vía pública" },
                new TipoIncidencia { TipoId = 2, Nombre = "Contenedor dañado", Descripcion = "Contenedor roto o en mal estado" },
                new TipoIncidencia { TipoId = 3, Nombre = "Punto clandestino", Descripcion = "Vertedero informal detectado" }
            );

            // Datos semilla — Sectores de Trujillo
            modelBuilder.Entity<Sector>().HasData(
                new Sector { SectorId = 1, Nombre = "Centro", Descripcion = "Centro histórico de Trujillo" },
                new Sector { SectorId = 2, Nombre = "El Porvenir", Descripcion = "Distrito El Porvenir" },
                new Sector { SectorId = 3, Nombre = "Florencia de Mora", Descripcion = "Distrito Florencia de Mora" },
                new Sector { SectorId = 4, Nombre = "La Esperanza", Descripcion = "Distrito La Esperanza" },
                new Sector { SectorId = 5, Nombre = "Víctor Larco", Descripcion = "Distrito Víctor Larco Herrera" }
            );
            // Usuario administrador por defecto
            modelBuilder.Entity<Usuario>().HasData(
                new Usuario
                {
                    UsuarioId = 1,
                    Nombre = "Admin Trujillo",
                    Correo = "admin@trujillolimpio.com",
                    ContrasenaHash = BCrypt.Net.BCrypt.HashPassword("Admin123"),
                    Telefono = "999999999",
                    Activo = true,
                    RolId = 2 // Administrador
                }
            );
        }
    }
}
