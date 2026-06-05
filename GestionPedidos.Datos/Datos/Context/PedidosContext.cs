using GestionPedidos.Datos.Entidades;
using Microsoft.EntityFrameworkCore;

namespace GestionPedidos.Datos.Context
{
    public class PedidosContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Conexion a SQL Server LocalDB, siguiendo el estilo trabajado en clase.
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=GestionPedidosDb;Trusted_Connection=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.HasKey(c => c.ClienteId);

                entity.Property(c => c.Nombre)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(c => c.Apellido)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(c => c.Email)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(c => c.Activo)
                    .HasDefaultValue(true);

                entity.HasMany(c => c.Pedidos)
                    .WithOne(p => p.Cliente)
                    .HasForeignKey(p => p.ClienteId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Producto>(entity =>
            {
                entity.HasKey(p => p.ProductoId);

                entity.Property(p => p.Nombre)
                    .IsRequired()
                    .HasMaxLength(80);

                entity.Property(p => p.Precio)
                    .HasPrecision(10, 2);

                entity.Property(p => p.Activo)
                    .HasDefaultValue(true);

                entity.HasMany(p => p.DetallesPedido)
                    .WithOne(d => d.Producto)
                    .HasForeignKey(d => d.ProductoId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Pedido>(entity =>
            {
                entity.HasKey(p => p.PedidoId);

                entity.Property(p => p.FechaCreacion)
                    .IsRequired();

                entity.Property(p => p.Subtotal)
                    .HasPrecision(10, 2);

                entity.Property(p => p.Descuento)
                    .HasPrecision(10, 2);

                entity.Property(p => p.Total)
                    .HasPrecision(10, 2);

                entity.HasMany(p => p.Detalles)
                    .WithOne(d => d.Pedido)
                    .HasForeignKey(d => d.PedidoId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<DetallePedido>(entity =>
            {
                entity.HasKey(d => d.DetallePedidoId);

                entity.Property(d => d.PrecioUnitario)
                    .HasPrecision(10, 2);

                entity.Property(d => d.Subtotal)
                    .HasPrecision(10, 2);
            });
        }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<DetallePedido> DetallePedidos { get; set; }
    }
}
