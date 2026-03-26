using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Cliente> clientes => Set<Cliente>();
        public DbSet<Producto> productos => Set<Producto>();

        public DbSet<Pedido> pedidos => Set<Pedido>();
        public DbSet<DetallePedido> detallePedidos => Set<DetallePedido>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Nombre).HasMaxLength(50).IsRequired();
                entity.Property(c => c.Email).HasMaxLength(100).IsRequired();
                entity.Property(c => c.Telefono).HasMaxLength(10).IsRequired();
            });

            modelBuilder.Entity<Producto>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Nombre).HasMaxLength(50).IsRequired();
                entity.Property(c => c.Precio).HasPrecision(10,2).IsRequired();
                entity.Property(c => c.Stock).HasPrecision(10,2).IsRequired();
                entity.Property(c => c.Sku).HasMaxLength(20).IsRequired();
            });

            modelBuilder.Entity<Pedido>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Total).HasPrecision(10,2).IsRequired();
                entity.Property(p => p.Estado).HasMaxLength(10).IsRequired();
                entity.Property(p => p.Fecha).IsRequired();
                entity.HasOne(p => p.Cliente)
                .WithMany(c => c.Pedidos)
                .HasForeignKey(p => p.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<DetallePedido>(entity =>
            {
                entity.HasKey(d => d.Id);
                entity.Property(d => d.Cantidad).HasPrecision(10,2).IsRequired();
                entity.Property(d => d.PrecioUnitario).HasPrecision(10,2).IsRequired();
                entity.HasOne(d => d.Pedido)
                .WithMany(p => p.Detalles)
                .HasForeignKey(d => d.PedidoId)
                .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.Producto)
                .WithMany(d => d.DetallesPedido)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);
            });

        }
    }
}
