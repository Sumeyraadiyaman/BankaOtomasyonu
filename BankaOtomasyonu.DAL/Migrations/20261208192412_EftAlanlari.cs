using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BankaOtomasyonu.DAL.Migrations
{
    /// <inheritdoc />
    public partial class EftAlanlari : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AliciAdSoyad",
                table: "Islemler",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AliciIban",
                table: "Islemler",
                type: "nvarchar(26)",
                maxLength: 26,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Masraf",
                table: "Islemler",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AliciAdSoyad",
                table: "Islemler");

            migrationBuilder.DropColumn(
                name: "AliciIban",
                table: "Islemler");

            migrationBuilder.DropColumn(
                name: "Masraf",
                table: "Islemler");
        }
    }
}
