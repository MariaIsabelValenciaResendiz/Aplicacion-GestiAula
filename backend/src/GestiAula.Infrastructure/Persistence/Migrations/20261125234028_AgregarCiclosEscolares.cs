using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestiAula.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AgregarCiclosEscolares : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Activo",
                table: "Profesores",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "Expediente",
                table: "Profesores",
                type: "varchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaNacimiento",
                table: "Profesores",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CicloEscolarId",
                table: "Grupos",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CiclosEscolares",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(9)", maxLength: 9, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Estado = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FechaInicio = table.Column<DateTime>(type: "date", nullable: true),
                    FechaFin = table.Column<DateTime>(type: "date", nullable: true),
                    Descripcion = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CiclosEscolares", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            // Los profesores que ya existen reciben un expediente (por ejemplo 20260001)
            // antes de crear el índice único, para que no se repitan los vacíos.
            migrationBuilder.Sql(
                "UPDATE Profesores SET Expediente = CONCAT('2026', LPAD(Id, 4, '0')) WHERE Expediente = '';");

            migrationBuilder.CreateIndex(
                name: "IX_Profesores_Expediente",
                table: "Profesores",
                column: "Expediente",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Grupos_CicloEscolarId_Grado_Nombre",
                table: "Grupos",
                columns: new[] { "CicloEscolarId", "Grado", "Nombre" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CiclosEscolares_Nombre",
                table: "CiclosEscolares",
                column: "Nombre",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Grupos_CiclosEscolares_CicloEscolarId",
                table: "Grupos",
                column: "CicloEscolarId",
                principalTable: "CiclosEscolares",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Grupos_CiclosEscolares_CicloEscolarId",
                table: "Grupos");

            migrationBuilder.DropTable(
                name: "CiclosEscolares");

            migrationBuilder.DropIndex(
                name: "IX_Profesores_Expediente",
                table: "Profesores");

            migrationBuilder.DropIndex(
                name: "IX_Grupos_CicloEscolarId_Grado_Nombre",
                table: "Grupos");

            migrationBuilder.DropColumn(
                name: "Activo",
                table: "Profesores");

            migrationBuilder.DropColumn(
                name: "Expediente",
                table: "Profesores");

            migrationBuilder.DropColumn(
                name: "FechaNacimiento",
                table: "Profesores");

            migrationBuilder.DropColumn(
                name: "CicloEscolarId",
                table: "Grupos");
        }
    }
}