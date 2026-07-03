using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrujilloLimpioAPI.Migrations
{
    /// <inheritdoc />
    public partial class AgregarAdmin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "UsuarioId", "Activo", "ContrasenaHash", "Correo", "Nombre", "RolId", "Telefono" },
                values: new object[] { 1, true, "$2a$11$lALNgY/KkBmVW5Q1rMUV9.BRvoKlULZjfmhf9ngOX69MurROCXJSe", "admin@trujillolimpio.com", "Admin Trujillo", 2, "999999999" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "UsuarioId",
                keyValue: 1);
        }
    }
}
