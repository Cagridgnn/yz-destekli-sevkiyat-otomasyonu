using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lojistik.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "arac",
                columns: table => new
                {
                    AracId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Plaka = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MarkaModel = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KapasiteKg = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Durum = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_arac", x => x.AracId);
                });

            migrationBuilder.CreateTable(
                name: "kul_ekran",
                columns: table => new
                {
                    EkranId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MenudekiAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FormAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Versiyon = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_kul_ekran", x => x.EkranId);
                });

            migrationBuilder.CreateTable(
                name: "kullanici",
                columns: table => new
                {
                    KullaniciId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KullaniciAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SifreHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rol = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_kullanici", x => x.KullaniciId);
                });

            migrationBuilder.CreateTable(
                name: "musteri",
                columns: table => new
                {
                    MusteriId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Unvan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    YetkiliKisi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Adres = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_musteri", x => x.MusteriId);
                });

            migrationBuilder.CreateTable(
                name: "sofor",
                columns: table => new
                {
                    SoforId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdSoyad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sofor", x => x.SoforId);
                });

            migrationBuilder.CreateTable(
                name: "sevkiyat",
                columns: table => new
                {
                    SevkiyatId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MusteriId = table.Column<int>(type: "int", nullable: false),
                    AracId = table.Column<int>(type: "int", nullable: false),
                    SoforId = table.Column<int>(type: "int", nullable: false),
                    CikisTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TahminiVaris = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Durum = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AiRiskSkoru = table.Column<double>(type: "float", nullable: true),
                    AiOnerisi = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sevkiyat", x => x.SevkiyatId);
                    table.ForeignKey(
                        name: "FK_sevkiyat_arac_AracId",
                        column: x => x.AracId,
                        principalTable: "arac",
                        principalColumn: "AracId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_sevkiyat_musteri_MusteriId",
                        column: x => x.MusteriId,
                        principalTable: "musteri",
                        principalColumn: "MusteriId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_sevkiyat_sofor_SoforId",
                        column: x => x.SoforId,
                        principalTable: "sofor",
                        principalColumn: "SoforId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_sevkiyat_AracId",
                table: "sevkiyat",
                column: "AracId");

            migrationBuilder.CreateIndex(
                name: "IX_sevkiyat_MusteriId",
                table: "sevkiyat",
                column: "MusteriId");

            migrationBuilder.CreateIndex(
                name: "IX_sevkiyat_SoforId",
                table: "sevkiyat",
                column: "SoforId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "kul_ekran");

            migrationBuilder.DropTable(
                name: "kullanici");

            migrationBuilder.DropTable(
                name: "sevkiyat");

            migrationBuilder.DropTable(
                name: "arac");

            migrationBuilder.DropTable(
                name: "musteri");

            migrationBuilder.DropTable(
                name: "sofor");
        }
    }
}
