using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace NewUp2.Models;

public partial class ShoesContext : DbContext
{
    public ShoesContext()
    {
    }

    public ShoesContext(DbContextOptions<ShoesContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Categorye> Categoryes { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Production> Productions { get; set; }

    public virtual DbSet<ProductsInOrder> ProductsInOrders { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<SecondCategorye> SecondCategoryes { get; set; }

    public virtual DbSet<Size> Sizes { get; set; }

    public virtual DbSet<StockItem> StockItems { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseNpgsql("Host=100.65.4.111;Port=5432;Database=shoes;username=postgres;password=84733279095");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categorye>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("categoryes_pkey");

            entity.ToTable("categoryes");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(70)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("orders_pkey");

            entity.ToTable("orders");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DateOrder).HasColumnName("date_order");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.Orders)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("orders_user_id_fkey");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("products_pkey");

            entity.ToTable("products");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Image).HasColumnName("image");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.Price)
                .HasPrecision(10, 2)
                .HasColumnName("price");
            entity.Property(e => e.ProductionId).HasColumnName("production_id");
            entity.Property(e => e.SecondCategoryId).HasColumnName("second_category_id");
            entity.Property(e => e.Sostav).HasColumnName("sostav");

            entity.HasOne(d => d.Production).WithMany(p => p.Products)
                .HasForeignKey(d => d.ProductionId)
                .HasConstraintName("products_production_id_fkey");

            entity.HasOne(d => d.SecondCategory).WithMany(p => p.Products)
                .HasForeignKey(d => d.SecondCategoryId)
                .HasConstraintName("products_second_category_id_fkey");
        });

        modelBuilder.Entity<Production>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("productions_pkey");

            entity.ToTable("productions");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(70)
                .HasColumnName("name");
        });

        modelBuilder.Entity<ProductsInOrder>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("products_in_order_pkey");

            entity.ToTable("products_in_order");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Count).HasColumnName("count");
            entity.Property(e => e.OrderId).HasColumnName("order_id");
            entity.Property(e => e.PriceForOne)
                .HasPrecision(10, 2)
                .HasColumnName("price_for_one");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.Size)
                .HasPrecision(10, 2)
                .HasColumnName("size");

            entity.HasOne(d => d.Order).WithMany(p => p.ProductsInOrders)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("products_in_order_order_id_fkey");

            entity.HasOne(d => d.Product).WithMany(p => p.ProductsInOrders)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("products_in_order_product_id_fkey");

            entity.HasOne(d => d.SizeNavigation).WithMany(p => p.ProductsInOrders)
                .HasForeignKey(d => d.Size)
                .HasConstraintName("sizeconstaint");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("roles_pkey");

            entity.ToTable("roles");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(70)
                .HasColumnName("name");
        });

        modelBuilder.Entity<SecondCategorye>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("second_categoryes_pkey");

            entity.ToTable("second_categoryes");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.Name)
                .HasMaxLength(70)
                .HasColumnName("name");

            entity.HasOne(d => d.Category).WithMany(p => p.SecondCategoryes)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("second_categoryes_category_id_fkey");
        });

        modelBuilder.Entity<Size>(entity =>
        {
            entity.HasKey(e => e.SizeName).HasName("sizes_pkey");

            entity.ToTable("sizes");

            entity.Property(e => e.SizeName)
                .HasPrecision(10, 2)
                .HasColumnName("size_name");
        });

        modelBuilder.Entity<StockItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("stock_items_pkey");

            entity.ToTable("stock_items");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CountForOrder).HasColumnName("count_for_order");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.Size)
                .HasPrecision(10, 2)
                .HasColumnName("size");

            entity.HasOne(d => d.Product).WithMany(p => p.StockItems)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("stock_items_product_id_fkey");

            entity.HasOne(d => d.SizeNavigation).WithMany(p => p.StockItems)
                .HasForeignKey(d => d.Size)
                .HasConstraintName("sizescontra");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");

            entity.ToTable("users");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Login)
                .HasMaxLength(70)
                .HasColumnName("login");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
            entity.Property(e => e.Patronymic)
                .HasMaxLength(150)
                .HasColumnName("patronymic");
            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.Surname)
                .HasMaxLength(150)
                .HasColumnName("surname");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("users_role_id_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
