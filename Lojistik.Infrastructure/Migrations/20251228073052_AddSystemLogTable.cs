using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lojistik.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSystemLogTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AiOnerisi",
                table: "sevkiyat");

            migrationBuilder.DropColumn(
                name: "AiRiskSkoru",
                table: "sevkiyat");

            migrationBuilder.CreateTable(
                name: "system_log",
                columns: table => new
                {
                    SystemLogId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Seviye = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mesaj = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KullaniciAdi = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_system_log", x => x.SystemLogId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "system_log");

            migrationBuilder.AddColumn<string>(
                name: "AiOnerisi",
                table: "sevkiyat",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<double>(
                name: "AiRiskSkoru",
                table: "sevkiyat",
                type: "float",
                nullable: true);
        }
    }
}
