using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lojistik.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddResimYoluToArac : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            /*
            // All operations commented out because DB already has these changes
            // but Migration History is out of sync.
            */
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IslemTuru",
                table: "system_log");

            migrationBuilder.DropColumn(
                name: "MesafeKm",
                table: "musteri");

            migrationBuilder.DropColumn(
                name: "ResimYolu",
                table: "arac");

            migrationBuilder.AlterColumn<DateTime>(
                name: "Tarih",
                table: "system_log",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Seviye",
                table: "system_log",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Mesaj",
                table: "system_log",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "KullaniciAdi",
                table: "system_log",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
