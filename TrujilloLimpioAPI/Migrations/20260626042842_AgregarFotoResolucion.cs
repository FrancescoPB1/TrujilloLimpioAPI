using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrujilloLimpioAPI.Migrations
{
    /// <inheritdoc />
    public partial class AgregarFotoResolucion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FotoResolucionUrl",
                table: "Reportes",
                type: "TEXT",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "UsuarioId",
                keyValue: 1,
                column: "ContrasenaHash",
                value: "$2a$11$b29FiVJOtTlOageC/HSgNeANJX/o4xyGH.kv9IRVz8rsonRaSKVf2");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FotoResolucionUrl",
                table: "Reportes");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "UsuarioId",
                keyValue: 1,
                column: "ContrasenaHash",
                value: "$2a$11$pG43Uer2ST1frWrKDkwSo.ATT/b90wdLpaTtvtg54oqN85x3jJThS");
        }
    }
}
