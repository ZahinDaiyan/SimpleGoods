using Microsoft.EntityFrameworkCore;
using SimpleGoodsDAL.Models;

namespace SimpleGoodsDAL.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<SaleItem> SaleItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<UserRole>()
                .HasKey(ur => new { ur.UserId, ur.RoleId });

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(ur => ur.UserId);

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(ur => ur.RoleId);

            // Prevent deleting a Product if it exists in past SaleItems
            modelBuilder.Entity<SaleItem>()
                .HasOne(si => si.Product)
                .WithMany()
                .HasForeignKey(si => si.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Cascade delete SaleItems only if a Sale itself is deleted
            modelBuilder.Entity<SaleItem>()
                .HasOne(si => si.Sale)
                .WithMany(s => s.SaleItems)
                .HasForeignKey(si => si.SaleId)
                .OnDelete(DeleteBehavior.Cascade);

            // Prevent deleting a User who has Sales history
            modelBuilder.Entity<Sale>()
                .HasOne(s => s.User)
                .WithMany()
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Role>().HasData(
                new Role { RoleId = 1, RoleName = "Admin" },
                new Role { RoleId = 2, RoleName = "Employee" },
                new Role { RoleId = 3, RoleName = "Customer" }
            );

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = 10,
                    UserName = "Admin",
                    EmailAddress = "admin@gmail.com",
                    Password = "admin123"
                },
                new User
                {
                    UserId = 11,
                    UserName = "Employee",
                    EmailAddress = "employee@gmail.com",
                    Password = "employee123"
                },
                new User
                {
                    UserId = 12,
                    UserName = "Customer",
                    EmailAddress = "customer@gmail.com",
                    Password = "customer123"
                }
            );

            modelBuilder.Entity<UserRole>().HasData(
                new UserRole { UserId = 10, RoleId = 1 },
                new UserRole { UserId = 11, RoleId = 2 },
                new UserRole { UserId = 12, RoleId = 3 }
            );

            modelBuilder.Entity<Category>().HasData(
                new Category
                {
                    CategoryId = 1,
                    Name = "Electronics",
                    Description = "Gadgets, accessories, and daily tech.",
                    IsActive = true
                },
                new Category
                {
                    CategoryId = 2,
                    Name = "Groceries",
                    Description = "Pantry staples and everyday essentials.",
                    IsActive = true
                },
                new Category
                {
                    CategoryId = 3,
                    Name = "Apparel",
                    Description = "Casual wear and basic clothing.",
                    IsActive = true
                }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    ProductId = 1,
                    Name = "Wireless Mouse",
                    Description = "Dual-mode ergonomic wireless mouse.",
                    Price = 25.00m,
                    StockQuantity = 50,
                    IsActive = true,
                    CategoryId = 1,
                    CreatedByUserId = 10,
                    CreatedAt = new DateTime(2026, 12, 27, 0, 0, 0, DateTimeKind.Utc)
                },
                new Product
                {
                    ProductId = 2,
                    Name = "Mechanical Keyboard",
                    Description = "Compact 75% wired mechanical keyboard.",
                    Price = 65.50m,
                    StockQuantity = 30,
                    IsActive = true,
                    CategoryId = 1,
                    CreatedByUserId = 10,
                    CreatedAt = new DateTime(2026, 12, 27, 0, 0, 0, DateTimeKind.Utc)
                },
                new Product
                {
                    ProductId = 3,
                    Name = "Black Coffee Beans",
                    Description = "250g medium-dark roast whole beans.",
                    Price = 12.99m,
                    StockQuantity = 100,
                    IsActive = true,
                    CategoryId = 2,
                    CreatedByUserId = 11,
                    CreatedAt = new DateTime(2026, 12, 27, 0, 0, 0, DateTimeKind.Utc)
                },
                new Product
                {
                    ProductId = 4,
                    Name = "Cotton T-Shirt",
                    Description = "100% combed cotton crew neck tee.",
                    Price = 15.00m,
                    StockQuantity = 75,
                    IsActive = true,
                    CategoryId = 3,
                    CreatedByUserId = 11,
                    CreatedAt = new DateTime(2026, 12, 27, 0, 0, 0, DateTimeKind.Utc)
                }
            );
        }
    }
}