using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrujilloLimpioAPI.Migrations
{
    /// <inheritdoc />
    public partial class AgregarColumnaDireccion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Direccion",
                table: "Reportes",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "UsuarioId",
                keyValue: 1,
                column: "ContrasenaHash",
                value: "$2a$11$pG43Uer2ST1frWrKDkwSo.ATT/b90wdLpaTtvtg54oqN85x3jJThS");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Direccion",
                table: "Reportes");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "UsuarioId",
                keyValue: 1,
                column: "ContrasenaHash",
                value: "$2a$11$m2ADSDqkU8ymRbWiVytw6OV761fH6jib/BWKhISGCaEMYZnWI/pNe");
        }
    }
}
