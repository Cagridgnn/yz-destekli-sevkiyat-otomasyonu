using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lojistik.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveKulEkran : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "kul_ekran");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "kul_ekran",
                columns: table => new
                {
                    EkranId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FormAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MenudekiAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Versiyon = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_kul_ekran", x => x.EkranId);
                });
        }
    }
}
