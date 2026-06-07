using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaAdopciones.Data.Migrations
{
    /// <inheritdoc />
    public partial class AgregarCampos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Comentario",
                table: "Solicitudes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Recomendacion",
                table: "Seguimientos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Correo",
                table: "Refugios",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Raza",
                table: "Mascotas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Correo",
                table: "Adoptantes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Comentario",
                table: "Solicitudes");

            migrationBuilder.DropColumn(
                name: "Recomendacion",
                table: "Seguimientos");

            migrationBuilder.DropColumn(
                name: "Correo",
                table: "Refugios");

            migrationBuilder.DropColumn(
                name: "Raza",
                table: "Mascotas");

            migrationBuilder.DropColumn(
                name: "Correo",
                table: "Adoptantes");
        }
    }
}
