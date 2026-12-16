using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DA.Migrations
{
    /// <inheritdoc />
    public partial class ConcurrenciaBitacoraYResumenSp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "SolicitudesAdopcion",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AddColumn<int>(
                name: "CantidadOtrasMascotas",
                table: "Adoptantes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "ExperienciaPreviaMascotas",
                table: "Adoptantes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HayNinosEnCasa",
                table: "Adoptantes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "HorasFueraDeCasa",
                table: "Adoptantes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "BitacoraSolicitudes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SolicitudId = table.Column<int>(type: "int", nullable: false),
                    EstadoAnterior = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    EstadoNuevo = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    UsuarioCorreo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Comentario = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FechaUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BitacoraSolicitudes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BitacoraSolicitudes_SolicitudesAdopcion_SolicitudId",
                        column: x => x.SolicitudId,
                        principalTable: "SolicitudesAdopcion",
                        principalColumn: "IdSolicitud",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BitacoraSolicitudes_SolicitudId_FechaUtc",
                table: "BitacoraSolicitudes",
                columns: new[] { "SolicitudId", "FechaUtc" });

            migrationBuilder.Sql("""
                CREATE OR ALTER PROCEDURE dbo.sp_ResumenTableroRefugio
                AS
                BEGIN
                    SET NOCOUNT ON;

                    SELECT
                        (SELECT COUNT(*) FROM dbo.Animales WHERE Activo = 1 AND Estado = 'Disponible') AS AnimalesDisponibles,
                        (SELECT COUNT(*) FROM dbo.SolicitudesAdopcion WHERE Estado IN (0, 1, 2)) AS SolicitudesActivas,
                        (SELECT COUNT(*) FROM dbo.Animales WHERE Estado = 'Adoptado') AS AdopcionesCompletadas,
                        (SELECT COUNT(*) FROM dbo.SeguimientosPostAdopcion WHERE Estado = 'Pendiente') AS SeguimientosPendientes;
                END
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.sp_ResumenTableroRefugio;");

            migrationBuilder.DropTable(
                name: "BitacoraSolicitudes");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "SolicitudesAdopcion");

            migrationBuilder.DropColumn(
                name: "CantidadOtrasMascotas",
                table: "Adoptantes");

            migrationBuilder.DropColumn(
                name: "ExperienciaPreviaMascotas",
                table: "Adoptantes");

            migrationBuilder.DropColumn(
                name: "HayNinosEnCasa",
                table: "Adoptantes");

            migrationBuilder.DropColumn(
                name: "HorasFueraDeCasa",
                table: "Adoptantes");
        }
    }
}
