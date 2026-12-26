using System;
using System.Collections.Generic;
using MasterLoyaltyModel.Models;
using Microsoft.EntityFrameworkCore;

namespace MasterLoyaltyModel.DBContext;

public partial class MasterLoyaltyContext : DbContext
{
    public MasterLoyaltyContext()
    {
    }

    public MasterLoyaltyContext(DbContextOptions<MasterLoyaltyContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Articulo> Articulos { get; set; }

    public virtual DbSet<ArticuloTienda> ArticuloTienda { get; set; }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<ClienteArticulo> ClienteArticulos { get; set; }

    public virtual DbSet<Tienda> Tienda { get; set; }
    public DbSet<CarritoItem> CarritoItems => Set<CarritoItem>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Articulo>(entity =>
        {
            entity.HasIndex(e => e.Descripcion, "IX_Articulos_Descripcion");

            entity.HasIndex(e => e.Codigo, "UQ_Articulos_Codigo").IsUnique();

            entity.Property(e => e.Codigo).HasMaxLength(50);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Descripcion).HasMaxLength(300);
            entity.Property(e => e.Imagen).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Precio).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UpdatedAt).HasPrecision(0);
        });

        modelBuilder.Entity<ArticuloTienda>(entity =>
        {
            entity.HasKey(e => e.ArticuloTiendaId);

            entity.HasIndex(e => e.ArticuloId, "IX_ArticuloTienda_ArticuloId");

            entity.HasIndex(e => e.TiendaId, "IX_ArticuloTienda_TiendaId");

            entity.HasIndex(e => new { e.ArticuloId, e.TiendaId }, "UQ_ArticuloTienda_Articulo_Tienda").IsUnique();

            entity.Property(e => e.Fecha)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Precio).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Articulo).WithMany(p => p.ArticuloTienda)
                .HasForeignKey(d => d.ArticuloId)
                .HasConstraintName("FK_ArticuloTienda_Articulos");

            entity.HasOne(d => d.Tienda).WithMany(p => p.ArticuloTienda)
                .HasForeignKey(d => d.TiendaId)
                .HasConstraintName("FK_ArticuloTienda_Tienda");
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasIndex(e => e.Email, "IX_Clientes_Email");

            entity.HasIndex(e => e.Email, "UQ_Clientes_Email").IsUnique();

            entity.Property(e => e.Apellidos).HasMaxLength(150);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Direccion).HasMaxLength(300);
            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.PasswordHash).HasMaxLength(256);
            entity.Property(e => e.Rol)
                .HasMaxLength(20)
                .HasDefaultValue("Cliente");
            entity.Property(e => e.UpdatedAt).HasPrecision(0);
        });

        modelBuilder.Entity<ClienteArticulo>(entity =>
        {
            entity.ToTable("ClienteArticulo");

            entity.HasIndex(e => e.ArticuloId, "IX_ClienteArticulo_ArticuloId");

            entity.HasIndex(e => e.ClienteId, "IX_ClienteArticulo_ClienteId");

            entity.HasIndex(e => new { e.ClienteId, e.ArticuloId }, "IX_ClienteArticulo_Cliente_Articulo");

            entity.Property(e => e.Cantidad).HasDefaultValue(1);
            entity.Property(e => e.Fecha)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Articulo).WithMany(p => p.ClienteArticulos)
                .HasForeignKey(d => d.ArticuloId)
                .HasConstraintName("FK_ClienteArticulo_Articulos");

            entity.HasOne(d => d.Cliente).WithMany(p => p.ClienteArticulos)
                .HasForeignKey(d => d.ClienteId)
                .HasConstraintName("FK_ClienteArticulo_Clientes");
        });

        modelBuilder.Entity<Tienda>(entity =>
        {
            entity.HasKey(e => e.TiendaId);

            entity.HasIndex(e => e.Sucursal, "UQ_Tienda_Sucursal").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Direccion).HasMaxLength(300);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Sucursal).HasMaxLength(150);
            entity.Property(e => e.UpdatedAt).HasPrecision(0);
        });

        modelBuilder.Entity<CarritoItem>(entity =>
        {
            entity.ToTable("CarritoItems");

            entity.HasKey(e => e.CarritoItemId);

            entity.HasIndex(e => e.ArticuloId, "IX_CarritoItems_ArticuloId");
            entity.HasIndex(e => e.ClienteId, "IX_CarritoItems_ClienteId");
            entity.HasIndex(e => new { e.ClienteId, e.ArticuloId }, "UQ_CarritoItems_Cliente_Articulo").IsUnique();

            entity.Property(e => e.Cantidad).HasDefaultValue(1);
            entity.Property(e => e.FechaAgregado)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Articulo).WithMany()
                .HasForeignKey(d => d.ArticuloId)
                .HasConstraintName("FK_CarritoItems_Articulos");

            entity.HasOne(d => d.Cliente).WithMany()
                .HasForeignKey(d => d.ClienteId)
                .HasConstraintName("FK_CarritoItems_Clientes");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
