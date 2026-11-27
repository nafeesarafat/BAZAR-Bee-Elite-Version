using Microsoft.EntityFrameworkCore;
using NewProject.Api.Models;

namespace NewProject.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Product> Products => Set<Product>();

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Brand> Brands => Set<Brand>();

    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();

    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);


        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(x => x.Id);

            // BASIC INFORMATION

            entity.Property(x => x.FullName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.Email)
                .HasMaxLength(256)
                .IsRequired();

            entity.HasIndex(x => x.Email)
                .IsUnique();

            entity.Property(x => x.PasswordHash)
                .IsRequired();

            entity.Property(x => x.Role)
                .HasMaxLength(20)
                .HasDefaultValue("Customer");

            // CUSTOMER CODE

            entity.Property(x => x.CustomerCode)
                .HasMaxLength(20);

            entity.HasIndex(x => x.CustomerCode)
                .IsUnique()
                .HasFilter("[CustomerCode] IS NOT NULL");

            // PHONE NUMBER

            entity.Property(x => x.PhoneNumber)
                .HasMaxLength(20);

            // DATE OF BIRTH

            entity.Property(x => x.DateOfBirth)
                .HasColumnType("date");

            // ACCOUNT STATUS

            entity.Property(x => x.IsActive)
                .HasDefaultValue(true);

            entity.Property(x => x.IsDeleted)
                .HasDefaultValue(false);

            entity.Property(x => x.IsEmailVerified)
                .HasDefaultValue(false);

            // LOGIN SECURITY

            entity.Property(x => x.FailedLoginAttempts)
                .HasDefaultValue(0);

            // AUDIT

            entity.Property(x => x.CreatedAt)
                .IsRequired();

            // PROFILE

            entity.Property(x => x.Gender)
                .HasMaxLength(20);

            entity.Property(x => x.ProfileImage)
                .HasMaxLength(500);
        });


        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Name)
                .HasMaxLength(100)
                .IsRequired();

            entity.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<Brand>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Name)
                .HasMaxLength(100)
                .IsRequired();

            entity.HasIndex(x => x.Name).IsUnique();
        });


        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(x => x.Id);

            // BASIC INFORMATION

            entity.Property(x => x.Name)
                .HasMaxLength(160)
                .IsRequired();

            entity.Property(x => x.Description)
                .HasMaxLength(2000);

            // IDENTIFICATION

            entity.Property(x => x.SKU)
                .HasMaxLength(50)
                .IsRequired();

            entity.HasIndex(x => x.SKU)
                .IsUnique();

            entity.Property(x => x.Slug)
                .HasMaxLength(200)
                .IsRequired();

            entity.HasIndex(x => x.Slug)
                .IsUnique();

            // PRICING

            entity.Property(x => x.Price)
                .HasPrecision(18, 2);

            entity.Property(x => x.CompareAtPrice)
                .HasPrecision(18, 2);

            entity.Property(x => x.CostPrice)
                .HasPrecision(18, 2);

            // DiscountPercentage is calculated in C#.
            // It is not stored in the database.

            // PHYSICAL INFORMATION

            entity.Property(x => x.Weight)
                .HasPrecision(10, 3);

            // INVENTORY

            entity.Property(x => x.StockQuantity)
                .IsRequired();

            entity.Property(x => x.MinimumStockLevel)
                .HasDefaultValue(5);

            // PERFORMANCE

            entity.Property(x => x.ViewCount)
                .HasDefaultValue(0L);

            entity.Property(x => x.SoldCount)
                .HasDefaultValue(0L);

            entity.Property(x => x.IsNewArrival)
                .HasDefaultValue(false);

            // IMAGE

            entity.Property(x => x.ImageUrl)
                .HasMaxLength(500);

            // CATEGORY RELATIONSHIP

            entity.HasOne(x => x.Category)
                .WithMany(x => x.Products)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // BRAND RELATIONSHIP

            entity.HasOne(x => x.Brand)
                .WithMany(x => x.Products)
                .HasForeignKey(x => x.BrandId)
                .OnDelete(DeleteBehavior.Restrict);

            // USEFUL INDEXES
                        
            entity.HasIndex(x => new
            {
                x.IsActive,
                x.IsNewArrival,
                x.CreatedAtUtc
            });

            entity.HasIndex(x => new
            {
                x.IsActive,
                x.StockQuantity
            });
        });


        modelBuilder.Entity<Cart>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.HasIndex(x => x.UserId)
                .IsUnique();

            entity.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.HasIndex(x => new
            {
                x.CartId,
                x.ProductId
            }).IsUnique();

            entity.HasOne(x => x.Cart)
                .WithMany(x => x.Items)
                .HasForeignKey(x => x.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.HasIndex(x => x.OrderNumber)
                .IsUnique();

            entity.Property(x => x.TotalAmount)
                .HasPrecision(18, 2);

            entity.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.ProductName)
                .HasMaxLength(160)
                .IsRequired();

            entity.Property(x => x.UnitPrice)
                .HasPrecision(18, 2);

            entity.Property(x => x.Subtotal)
                .HasPrecision(18, 2);

            entity.HasOne(x => x.Order)
                .WithMany(x => x.Items)
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}