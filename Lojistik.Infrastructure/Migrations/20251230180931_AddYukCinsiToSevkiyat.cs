using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lojistik.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddYukCinsiToSevkiyat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "YukCinsi",
                table: "sevkiyat",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "YukCinsi",
                table: "sevkiyat");
        }
    }
}
