using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lojistik.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class OperationalImprovements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "YukMiktariKg",
                table: "sevkiyat",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "SoforId",
                table: "kullanici",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_kullanici_SoforId",
                table: "kullanici",
                column: "SoforId");

            migrationBuilder.AddForeignKey(
                name: "FK_kullanici_sofor_SoforId",
                table: "kullanici",
                column: "SoforId",
                principalTable: "sofor",
                principalColumn: "SoforId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_kullanici_sofor_SoforId",
                table: "kullanici");

            migrationBuilder.DropIndex(
                name: "IX_kullanici_SoforId",
                table: "kullanici");

            migrationBuilder.DropColumn(
                name: "YukMiktariKg",
                table: "sevkiyat");

            migrationBuilder.DropColumn(
                name: "SoforId",
                table: "kullanici");
        }
    }
}
