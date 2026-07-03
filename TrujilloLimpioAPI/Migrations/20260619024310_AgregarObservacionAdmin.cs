using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrujilloLimpioAPI.Migrations
{
    /// <inheritdoc />
    public partial class AgregarObservacionAdmin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ObservacionAdmin",
                table: "Reportes",
                type: "TEXT",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "UsuarioId",
                keyValue: 1,
                column: "ContrasenaHash",
                value: "$2a$11$m2ADSDqkU8ymRbWiVytw6OV761fH6jib/BWKhISGCaEMYZnWI/pNe");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ObservacionAdmin",
                table: "Reportes");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "UsuarioId",
                keyValue: 1,
                column: "ContrasenaHash",
                value: "$2a$11$lALNgY/KkBmVW5Q1rMUV9.BRvoKlULZjfmhf9ngOX69MurROCXJSe");
        }
    }
}
