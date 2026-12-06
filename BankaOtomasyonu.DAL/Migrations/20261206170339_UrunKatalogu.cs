using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BankaOtomasyonu.DAL.Migrations
{
    /// <inheritdoc />
    public partial class UrunKatalogu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "AylikGelir",
                table: "Musteriler",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "Urunler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Kategori = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    MinimumYas = table.Column<int>(type: "int", nullable: false),
                    MinimumAylikGelir = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    MinimumToplamBakiye = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Urunler", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Urunler",
                columns: new[] { "Id", "Aciklama", "Ad", "AktifMi", "Kategori", "MinimumAylikGelir", "MinimumToplamBakiye", "MinimumYas" },
                values: new object[,]
                {
                    { 1, "Günlük harcamalar için aidatsız kredi kartı.", "Kernel Classic Kart", true, "KrediKarti", 10000m, 0m, 18 },
                    { 2, "Yüksek limit ve market/akaryakıtta puan kazancı.", "Kernel Gold Kart", true, "KrediKarti", 25000m, 0m, 21 },
                    { 3, "Havalimanı salonu, seyahat sigortası ve en yüksek limit.", "Kernel Platinum Kart", true, "KrediKarti", 50000m, 50000m, 25 },
                    { 4, "12-36 ay vadeli, sabit faizli ihtiyaç kredisi.", "İhtiyaç Kredisi", true, "Kredi", 20000m, 0m, 21 },
                    { 5, "120 aya kadar vade, peşinat birikimi olan müşteriler için.", "Konut Kredisi", true, "Kredi", 60000m, 100000m, 25 },
                    { 6, "Atıl bakiyeyi faizle değerlendiren vadeli hesap.", "Kernel Vadeli Mevduat", true, "Mevduat", 0m, 10000m, 18 },
                    { 7, "USD/EUR ile birikim yaparak kur riskine karşı koruma.", "Döviz Hesabı", true, "Doviz", 0m, 25000m, 18 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Urunler");

            migrationBuilder.DropColumn(
                name: "AylikGelir",
                table: "Musteriler");
        }
    }
}
