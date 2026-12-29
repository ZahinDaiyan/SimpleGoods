using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SimpleGoodsDAL.Migrations
{
    /// <inheritdoc />
    public partial class GenerateTechCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Mechanical boards, barebones kits, switches, and custom keycap sets.", "Keyboards" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Lightweight wireless mice, control/speed deskmats, and ergonomic wrist rests.", "Mice & Desk" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Studio headphones, in-ear monitors, desktop DAC/amps, and USB microphones.", "Audio & IEMs" });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "Description", "IsActive", "Name" },
                values: new object[,]
                {
                    { 4, "Coiled aviator cables, GaN fast chargers, USB-C hubs, and braided cords.", true, "Cables & Power" },
                    { 5, "NVMe SSDs, external enclosures, RAM kits, and small-form-factor parts.", true, "Storage & Components" },
                    { 6, "Monitor light bars, warm desk lamps, and minimal aluminum stands.", true, "Lighting & Setup" }
                });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1,
                columns: new[] { "Description", "Name", "Price", "StockQuantity" },
                values: new object[] { "CNC aluminum wireless mechanical keyboard with gasket mount and hot-swap PCB.", "Keychron Q1 Pro 75%", 199.00m, 18 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Tri-mode wired/wireless mechanical keyboard with PBT keycaps and factory-lubed switches.", "Compact 75% Tactile Keyboard" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3,
                columns: new[] { "CreatedByUserId", "Description", "Name", "Price", "StockQuantity" },
                values: new object[] { 10, "54g symmetrical gaming mouse with 26K DPI optical sensor and 80-hour battery.", "Ultralight Wireless Mouse", 59.99m, 40 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4,
                columns: new[] { "Description", "Name", "Price", "StockQuantity" },
                values: new object[] { "Reference 250-ohm open-back headphones for mixing, gaming, and critical listening.", "Studio Open-Back Headphones", 149.00m, 22 });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "CategoryId", "CreatedAt", "CreatedByUserId", "Description", "ImageUrl", "IsActive", "Name", "Price", "StockQuantity", "UpdatedAt" },
                values: new object[,]
                {
                    { 5, 1, new DateTime(2026, 12, 27, 0, 0, 0, 0, DateTimeKind.Utc), 11, "Cherry-profile matte keycap set in slate navy and warm amber accents (142 keys).", null, true, "PBT Double-Shot Keycap Set", 42.00m, 45, null },
                    { 6, 2, new DateTime(2026, 12, 27, 0, 0, 0, 0, DateTimeKind.Utc), 10, "Quiet-click wireless mouse with Bluetooth 5.2 and 2.4GHz USB receiver.", null, true, "Dual-Mode Ergonomic Mouse", 25.00m, 50, null },
                    { 7, 2, new DateTime(2026, 12, 27, 0, 0, 0, 0, DateTimeKind.Utc), 11, "900x400mm stitched-edge cloth mat with water-resistant surface and rubber base.", null, true, "Topographic Control Deskmat", 24.50m, 8, null },
                    { 8, 3, new DateTime(2026, 12, 27, 0, 0, 0, 0, DateTimeKind.Utc), 10, "Detached 0.78mm 2-pin in-ear monitors with aluminum shell and balanced tuning.", null, true, "Dual-Dynamic Driver IEM", 49.99m, 35, null },
                    { 9, 3, new DateTime(2026, 12, 27, 0, 0, 0, 0, DateTimeKind.Utc), 10, "Desktop headphone amplifier supporting 32-bit/384kHz PCM with 3.5mm and 4.4mm outputs.", null, true, "Compact USB-C DAC/Amp", 79.00m, 6, null },
                    { 10, 4, new DateTime(2026, 12, 27, 0, 0, 0, 0, DateTimeKind.Utc), 11, "Double-sleeved braided keyboard cable with GX16 detachable metal connector.", null, true, "Coiled Aviator USB-C Cable", 28.00m, 60, null },
                    { 11, 4, new DateTime(2026, 12, 27, 0, 0, 0, 0, DateTimeKind.Utc), 10, "Compact gallium nitride wall charger with 3x USB-C PD and 1x USB-A fast charge.", null, true, "100W GaN 4-Port Charger", 54.00m, 32, null },
                    { 12, 4, new DateTime(2026, 12, 27, 0, 0, 0, 0, DateTimeKind.Utc), 11, "4K 60Hz HDMI, 100W passthrough PD, SD/microSD reader, and 3x USB 3.2 ports.", null, true, "7-in-1 Aluminum USB-C Hub", 38.50m, 27, null },
                    { 13, 5, new DateTime(2026, 12, 27, 0, 0, 0, 0, DateTimeKind.Utc), 10, "High-speed M.2 2280 internal SSD with up to 7,000 MB/s sequential read speeds.", null, true, "1TB PCIe 4.0 NVMe SSD", 84.99m, 19, null },
                    { 14, 5, new DateTime(2026, 12, 27, 0, 0, 0, 0, DateTimeKind.Utc), 11, "Tool-free aluminum M.2 SSD enclosure with 10Gbps transfer speed and thermal pad.", null, true, "USB 3.2 NVMe Enclosure", 22.00m, 42, null },
                    { 15, 5, new DateTime(2026, 12, 27, 0, 0, 0, 0, DateTimeKind.Utc), 10, "2x16GB low-profile desktop memory kit with matte black aluminum heatspreaders.", null, true, "32GB DDR5-6000 RAM Kit", 96.00m, 9, null },
                    { 16, 6, new DateTime(2026, 12, 27, 0, 0, 0, 0, DateTimeKind.Utc), 11, "Glare-free USB-powered screenbar with wireless rotary dimmer and warm/cool presets.", null, true, "Asymmetric Monitor Light Bar", 45.00m, 25, null },
                    { 17, 6, new DateTime(2026, 12, 27, 0, 0, 0, 0, DateTimeKind.Utc), 11, "Ergonomic elevated stand with non-slip silicone pads and open cooling airflow.", null, true, "Machined Aluminum Laptop Stand", 32.00m, 38, null },
                    { 18, 6, new DateTime(2026, 12, 27, 0, 0, 0, 0, DateTimeKind.Utc), 10, "Clamp-on matte steel hanger with curved silicone cradle for full-size headsets.", null, true, "Under-Desk Headphone Hook", 14.50m, 5, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Gadgets, accessories, and daily tech.", "Electronics" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Pantry staples and everyday essentials.", "Groceries" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Casual wear and basic clothing.", "Apparel" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1,
                columns: new[] { "Description", "Name", "Price", "StockQuantity" },
                values: new object[] { "Dual-mode ergonomic wireless mouse.", "Wireless Mouse", 25.00m, 50 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Compact 75% wired mechanical keyboard.", "Mechanical Keyboard" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3,
                columns: new[] { "CreatedByUserId", "Description", "Name", "Price", "StockQuantity" },
                values: new object[] { 11, "250g medium-dark roast whole beans.", "Black Coffee Beans", 12.99m, 100 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4,
                columns: new[] { "Description", "Name", "Price", "StockQuantity" },
                values: new object[] { "100% combed cotton crew neck tee.", "Cotton T-Shirt", 15.00m, 75 });
        }
    }
}
