using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
        }
    }
}
