using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RepairFlow.Web.Models;

namespace RepairFlow.Web.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<Cliente> Clientes => Set<Cliente>();
        public DbSet<Marca> Marcas => Set<Marca>();
        public DbSet<Equipo> Equipos => Set<Equipo>();
        public DbSet<Tecnico> Tecnicos => Set<Tecnico>();
        public DbSet<OrdenTrabajo> OrdenesTrabajo => Set<OrdenTrabajo>();
        public DbSet<Servicio> Servicios => Set<Servicio>();
        public DbSet<DetalleServicio> DetallesServicio => Set<DetalleServicio>();
        public DbSet<Material> Materiales => Set<Material>();
        public DbSet<DetalleMaterial> DetallesMaterial => Set<DetalleMaterial>();
        public DbSet<Factura> Facturas => Set<Factura>();
        public DbSet<Pago> Pagos => Set<Pago>();
        public DbSet<Garantia> Garantias => Set<Garantia>();
        public DbSet<Seguimiento> Seguimientos => Set<Seguimiento>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Cliente>(entity =>
            {
                entity.HasIndex(e => new { e.TipoDocumento, e.NumeroDocumento }).IsUnique();
                entity.Property(e => e.Nombre).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Apellido).IsRequired().HasMaxLength(100);
                entity.Property(e => e.TipoDocumento).IsRequired().HasMaxLength(20);
                entity.Property(e => e.NumeroDocumento).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Telefono).IsRequired().HasMaxLength(30);
                entity.Property(e => e.Correo).IsRequired().HasMaxLength(256);
                entity.Property(e => e.Direccion).IsRequired().HasMaxLength(300);
            });

            builder.Entity<Marca>(entity =>
            {
                entity.Property(e => e.Nombre).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Descripcion).HasMaxLength(300);
            });

            builder.Entity<Equipo>(entity =>
            {
                entity.Property(e => e.TipoEquipo).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Modelo).IsRequired().HasMaxLength(150);
                entity.Property(e => e.NumeroSerie).HasMaxLength(100);
                entity.Property(e => e.Descripcion).HasMaxLength(500);

                entity.HasOne(e => e.Cliente)
                    .WithMany(c => c.Equipos)
                    .HasForeignKey(e => e.ClienteId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Marca)
                    .WithMany(m => m.Equipos)
                    .HasForeignKey(e => e.MarcaId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Tecnico>(entity =>
            {
                entity.Property(e => e.UsuarioId).IsRequired().HasMaxLength(450);
                entity.Property(e => e.Nombre).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Apellido).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Especialidad).IsRequired().HasMaxLength(150);
                entity.Property(e => e.Telefono).HasMaxLength(30);
                entity.Property(e => e.Correo).IsRequired().HasMaxLength(256);

                entity.HasOne(e => e.Usuario)
                    .WithMany()
                    .HasForeignKey(e => e.UsuarioId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<OrdenTrabajo>(entity =>
            {
                entity.HasIndex(e => e.NumeroOrden).IsUnique();
                entity.Property(e => e.NumeroOrden).IsRequired().HasMaxLength(50);
                entity.Property(e => e.ProblemaReportado).IsRequired().HasMaxLength(2000);
                entity.Property(e => e.Diagnostico).HasMaxLength(2000);
                entity.Property(e => e.Solucion).HasMaxLength(2000);
                entity.Property(e => e.Observaciones).HasMaxLength(2000);

                entity.HasOne(e => e.Equipo)
                    .WithMany(q => q.OrdenesTrabajo)
                    .HasForeignKey(e => e.EquipoId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Tecnico)
                    .WithMany(t => t.OrdenesTrabajo)
                    .HasForeignKey(e => e.TecnicoId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Servicio>(entity =>
            {
                entity.Property(e => e.Nombre).IsRequired().HasMaxLength(150);
                entity.Property(e => e.Descripcion).HasMaxLength(500);
                entity.Property(e => e.Precio).HasPrecision(18, 2);
                entity.Property(e => e.Costo).HasPrecision(18, 2);
            });

            builder.Entity<DetalleServicio>(entity =>
            {
                entity.Property(e => e.PrecioUnitario).HasPrecision(18, 2);
                entity.Property(e => e.CostoUnitario).HasPrecision(18, 2);

                entity.HasOne(e => e.OrdenTrabajo)
                    .WithMany(o => o.DetallesServicio)
                    .HasForeignKey(e => e.OrdenTrabajoId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Servicio)
                    .WithMany(s => s.DetallesServicio)
                    .HasForeignKey(e => e.ServicioId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Material>(entity =>
            {
                entity.HasIndex(e => e.Codigo).IsUnique();
                entity.Property(e => e.Codigo).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Nombre).IsRequired().HasMaxLength(150);
                entity.Property(e => e.Descripcion).HasMaxLength(500);
                entity.Property(e => e.CostoUnitario).HasPrecision(18, 2);
                entity.Property(e => e.PrecioVenta).HasPrecision(18, 2);
            });

            builder.Entity<DetalleMaterial>(entity =>
            {
                entity.Property(e => e.CostoUnitario).HasPrecision(18, 2);
                entity.Property(e => e.PrecioUnitario).HasPrecision(18, 2);

                entity.HasOne(e => e.OrdenTrabajo)
                    .WithMany(o => o.DetallesMaterial)
                    .HasForeignKey(e => e.OrdenTrabajoId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Material)
                    .WithMany(m => m.DetallesMaterial)
                    .HasForeignKey(e => e.MaterialId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Factura>(entity =>
            {
                entity.HasIndex(e => e.NumeroFactura).IsUnique();
                entity.HasIndex(e => e.OrdenTrabajoId).IsUnique();
                entity.Property(e => e.NumeroFactura).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Subtotal).HasPrecision(18, 2);
                entity.Property(e => e.Descuento).HasPrecision(18, 2);
                entity.Property(e => e.Impuesto).HasPrecision(18, 2);
                entity.Property(e => e.Total).HasPrecision(18, 2);

                entity.HasOne(e => e.OrdenTrabajo)
                    .WithOne(o => o.Factura)
                    .HasForeignKey<Factura>(e => e.OrdenTrabajoId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Pago>(entity =>
            {
                entity.Property(e => e.Monto).HasPrecision(18, 2);
                entity.Property(e => e.Referencia).HasMaxLength(100);
                entity.Property(e => e.Observaciones).HasMaxLength(500);

                entity.HasOne(e => e.Factura)
                    .WithMany(f => f.Pagos)
                    .HasForeignKey(e => e.FacturaId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Garantia>(entity =>
            {
                entity.Property(e => e.Condiciones).IsRequired().HasMaxLength(1000);

                entity.HasOne(e => e.OrdenTrabajo)
                    .WithMany(o => o.Garantias)
                    .HasForeignKey(e => e.OrdenTrabajoId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Seguimiento>(entity =>
            {
                entity.Property(e => e.UsuarioId).IsRequired().HasMaxLength(450);
                entity.Property(e => e.Comentario).HasMaxLength(1000);

                entity.HasOne(e => e.OrdenTrabajo)
                    .WithMany(o => o.Seguimientos)
                    .HasForeignKey(e => e.OrdenTrabajoId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Usuario)
                    .WithMany()
                    .HasForeignKey(e => e.UsuarioId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
