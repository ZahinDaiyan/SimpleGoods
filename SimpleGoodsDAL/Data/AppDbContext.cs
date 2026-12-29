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

            var seedDate = new DateTime(2026, 12, 27, 0, 0, 0, DateTimeKind.Utc);

            modelBuilder.Entity<Category>().HasData(
                new Category
                {
                    CategoryId = 1,
                    Name = "Keyboards",
                    Description = "Mechanical boards, barebones kits, switches, and custom keycap sets.",
                    IsActive = true
                },
                new Category
                {
                    CategoryId = 2,
                    Name = "Mice & Desk",
                    Description = "Lightweight wireless mice, control/speed deskmats, and ergonomic wrist rests.",
                    IsActive = true
                },
                new Category
                {
                    CategoryId = 3,
                    Name = "Audio & IEMs",
                    Description = "Studio headphones, in-ear monitors, desktop DAC/amps, and USB microphones.",
                    IsActive = true
                },
                new Category
                {
                    CategoryId = 4,
                    Name = "Cables & Power",
                    Description = "Coiled aviator cables, GaN fast chargers, USB-C hubs, and braided cords.",
                    IsActive = true
                },
                new Category
                {
                    CategoryId = 5,
                    Name = "Storage & Components",
                    Description = "NVMe SSDs, external enclosures, RAM kits, and small-form-factor parts.",
                    IsActive = true
                },
                new Category
                {
                    CategoryId = 6,
                    Name = "Lighting & Setup",
                    Description = "Monitor light bars, warm desk lamps, and minimal aluminum stands.",
                    IsActive = true
                }
            );


            modelBuilder.Entity<Product>().HasData(
                // =========================
                // Keyboards (CategoryId = 1)
                // =========================
                new Product
                {
                    ProductId = 1,
                    Name = "Keychron Q1 Pro 75%",
                    Description = "CNC aluminum wireless mechanical keyboard with gasket mount and hot-swap PCB.",
                    ImageUrl = "https://cdn.shopify.com/s/files/1/0617/1534/9670/t/3/assets/q1proiso7-1680596851340-1681788842840.jpg?v=1681788846",
                    Price = 199.00m,
                    StockQuantity = 18,
                    IsActive = true,
                    CategoryId = 1,
                    CreatedByUserId = 10,
                    CreatedAt = seedDate
                },
                new Product
                {
                    ProductId = 2,
                    Name = "Compact 75% Tactile Keyboard",
                    Description = "Tri-mode wired/wireless mechanical keyboard with PBT keycaps and factory-lubed switches.",
                    ImageUrl = "https://chemicygaming.com/image/cache/gaming%20gear/keyboard/vortex/Mono%20Series/Mono%2075%20White-800x800.jpg",
                    Price = 65.50m,
                    StockQuantity = 30,
                    IsActive = true,
                    CategoryId = 1,
                    CreatedByUserId = 10,
                    CreatedAt = seedDate
                },
                new Product
                {
                    ProductId = 5,
                    Name = "PBT Double-Shot Keycap Set",
                    Description = "Cherry-profile matte keycap set in slate navy and warm amber accents (142 keys).",
                    ImageUrl = "https://www.caseking.de/dw/image/v2/BKRR_PRD/on/demandware.static/-/Sites-master-catalog-caseking/default/dw73f3c1e0/images/data/product/GAKC/GAKC-465/GAKC-465_58d2766bd4d06c8f31508dc7f301b0eacfb32b32.jpg?sw=800",
                    Price = 42.00m,
                    StockQuantity = 45,
                    IsActive = true,
                    CategoryId = 1,
                    CreatedByUserId = 11,
                    CreatedAt = seedDate
                },

                // =========================
                // Mice & Desk (CategoryId = 2)
                // =========================
                new Product
                {
                    ProductId = 3,
                    Name = "Ultralight Wireless Mouse",
                    Description = "54g symmetrical gaming mouse with 26K DPI optical sensor and 80-hour battery.",
                    ImageUrl = "https://ecommerce.datablitz.com.ph/cdn/shop/files/glorious-series-2-pro-ECOM-MAIN-IMAGE-1_1024x.jpg?v=1727172344",
                    Price = 59.99m,
                    StockQuantity = 40,
                    IsActive = true,
                    CategoryId = 2,
                    CreatedByUserId = 10,
                    CreatedAt = seedDate
                },
                new Product
                {
                    ProductId = 6,
                    Name = "Dual-Mode Ergonomic Mouse",
                    Description = "Quiet-click wireless mouse with Bluetooth 5.2 and 2.4GHz USB receiver.",
                    ImageUrl = "https://images-na.ssl-images-amazon.com/images/I/61c%2Bs6upB1L._AC_SL1484_.jpg",
                    Price = 25.00m,
                    StockQuantity = 50,
                    IsActive = true,
                    CategoryId = 2,
                    CreatedByUserId = 10,
                    CreatedAt = seedDate
                },
                new Product
                {
                    ProductId = 7,
                    Name = "Topographic Control Deskmat",
                    Description = "900x400mm stitched-edge cloth mat with water-resistant surface and rubber base.",
                    ImageUrl = "https://www.cdiscount.com/pdt2/3/4/2/3/700x700/aaacz71342/rw/--tapis-de-souris-gaming.jpg",
                    Price = 24.50m,
                    StockQuantity = 8,
                    IsActive = true,
                    CategoryId = 2,
                    CreatedByUserId = 11,
                    CreatedAt = seedDate
                },

                // =========================
                // Audio & IEMs (CategoryId = 3)
                // =========================
                new Product
                {
                    ProductId = 4,
                    Name = "Studio Open-Back Headphones",
                    Description = "Reference 250-ohm open-back headphones for mixing, gaming, and critical listening.",
                    ImageUrl = "https://bloomaudio.com/cdn/shop/files/AT-ATH-R30x-thumb-four_1024x1024.webp?v=1742233067",
                    Price = 149.00m,
                    StockQuantity = 22,
                    IsActive = true,
                    CategoryId = 3,
                    CreatedByUserId = 11,
                    CreatedAt = seedDate
                },
                new Product
                {
                    ProductId = 8,
                    Name = "Dual-Dynamic Driver IEM",
                    Description = "Detached 0.78mm 2-pin in-ear monitors with aluminum shell and balanced tuning.",
                    ImageUrl = "https://www.linsoul.com/cdn/shop/files/1_3c894fd1-5efd-479d-91cc-1bc8ed69e696.jpg?v=1690794512&width=1946",
                    Price = 49.99m,
                    StockQuantity = 35,
                    IsActive = true,
                    CategoryId = 3,
                    CreatedByUserId = 10,
                    CreatedAt = seedDate
                },
                new Product
                {
                    ProductId = 9,
                    Name = "Compact USB-C DAC/Amp",
                    Description = "Desktop headphone amplifier supporting 32-bit/384kHz PCM with 3.5mm and 4.4mm outputs.",
                    ImageUrl = "https://www.audiophonics.fr/47520/fiio-ka2-usb-c-portable-dac-headphone-amplifier-2x-cs43131-32bit-384khz-dsd256.jpg",
                    Price = 79.00m,
                    StockQuantity = 6,
                    IsActive = true,
                    CategoryId = 3,
                    CreatedByUserId = 10,
                    CreatedAt = seedDate
                },

                // =========================
                // Cables & Power (CategoryId = 4)
                // =========================
                new Product
                {
                    ProductId = 10,
                    Name = "Coiled Aviator USB-C Cable",
                    Description = "Double-sleeved braided keyboard cable with GX16 detachable metal connector.",
                    ImageUrl = "https://ausmodshop.com/cdn/shop/files/PXL_20250807_073650503_af3289d3-2bd3-45c5-bf78-bc3797670fae.jpg?v=1754637731&width=2400",
                    Price = 28.00m,
                    StockQuantity = 60,
                    IsActive = true,
                    CategoryId = 4,
                    CreatedByUserId = 11,
                    CreatedAt = seedDate
                },
                new Product
                {
                    ProductId = 11,
                    Name = "100W GaN 4-Port Charger",
                    Description = "Compact gallium nitride wall charger with 3x USB-C PD and 1x USB-A fast charge.",
                    ImageUrl = "https://images-cdn.ubuy.co.in/66820e3b7a06b1359418a409-tecknet-100w-usb-c-charger-gan-wall.jpg",
                    Price = 54.00m,
                    StockQuantity = 32,
                    IsActive = true,
                    CategoryId = 4,
                    CreatedByUserId = 10,
                    CreatedAt = seedDate
                },
                new Product
                {
                    ProductId = 12,
                    Name = "7-in-1 Aluminum USB-C Hub",
                    Description = "4K 60Hz HDMI, 100W passthrough PD, SD/microSD reader, and 3x USB 3.2 ports.",
                    ImageUrl = "https://api.esquire.co.za/Resources/Images/PageImage/UH7020C_UN_1.0_overview_port_with_text_large_20250115025036l.jpg",
                    Price = 38.50m,
                    StockQuantity = 27,
                    IsActive = true,
                    CategoryId = 4,
                    CreatedByUserId = 11,
                    CreatedAt = seedDate
                },

                // =========================
                // Storage & Components (CategoryId = 5)
                // =========================
                new Product
                {
                    ProductId = 13,
                    Name = "1TB PCIe 4.0 NVMe SSD",
                    Description = "High-speed M.2 2280 internal SSD with up to 7,000 MB/s sequential read speeds.",
                    ImageUrl = "https://jp.images-monotaro.com/Monotaro3/pi/highreso/mono03897008-241004-02.jpg",
                    Price = 84.99m,
                    StockQuantity = 19,
                    IsActive = true,
                    CategoryId = 5,
                    CreatedByUserId = 10,
                    CreatedAt = seedDate
                },
                new Product
                {
                    ProductId = 14,
                    Name = "USB 3.2 NVMe Enclosure",
                    Description = "Tool-free aluminum M.2 SSD enclosure with 10Gbps transfer speed and thermal pad.",
                    ImageUrl = "https://prtimes.jp/i/87893/3/resize/d87893-3-48e98c6cec5ade6f4f57-6.jpg",
                    Price = 22.00m,
                    StockQuantity = 42,
                    IsActive = true,
                    CategoryId = 5,
                    CreatedByUserId = 11,
                    CreatedAt = seedDate
                },
                new Product
                {
                    ProductId = 15,
                    Name = "32GB DDR5-6000 RAM Kit",
                    Description = "2x16GB low-profile desktop memory kit with matte black aluminum heatspreaders.",
                    ImageUrl = "https://i5.walmartimages.com/asr/7c352193-fa61-4714-b307-c5afc034ada5.fe7716c2e38e94b0bea7575ae3b423a8.jpeg?odnBg=FFFFFF&odnHeight=768&odnWidth=768",
                    Price = 96.00m,
                    StockQuantity = 9,
                    IsActive = true,
                    CategoryId = 5,
                    CreatedByUserId = 10,
                    CreatedAt = seedDate
                },

                // =========================
                // Lighting & Setup (CategoryId = 6)
                // =========================
                new Product
                {
                    ProductId = 16,
                    Name = "Asymmetric Monitor Light Bar",
                    Description = "Glare-free USB-powered screenbar with wireless rotary dimmer and warm/cool presets.",
                    ImageUrl = "https://gamertech.com.au/cdn/shop/files/68aecf762438b20fb19fb399.jpg?v=1759105479",
                    Price = 45.00m,
                    StockQuantity = 25,
                    IsActive = true,
                    CategoryId = 6,
                    CreatedByUserId = 11,
                    CreatedAt = seedDate
                },
                new Product
                {
                    ProductId = 17,
                    Name = "Machined Aluminum Laptop Stand",
                    Description = "Ergonomic elevated stand with non-slip silicone pads and open cooling airflow.",
                    ImageUrl = "https://www.nillkin.com/cdn/shop/products/ProDeskAdjustableLaptopStand-Sliver.jpg?v=1690029878&width=1000",
                    Price = 32.00m,
                    StockQuantity = 38,
                    IsActive = true,
                    CategoryId = 6,
                    CreatedByUserId = 11,
                    CreatedAt = seedDate
                },
                new Product
                {
                    ProductId = 18,
                    Name = "Under-Desk Headphone Hook",
                    Description = "Clamp-on matte steel hanger with curved silicone cradle for full-size headsets.",
                    ImageUrl = "https://images-na.ssl-images-amazon.com/images/I/41IETp3q9dL.jpg",
                    Price = 14.50m,
                    StockQuantity = 5,
                    IsActive = true,
                    CategoryId = 6,
                    CreatedByUserId = 10,
                    CreatedAt = seedDate
                }
            );


        }
    }
}