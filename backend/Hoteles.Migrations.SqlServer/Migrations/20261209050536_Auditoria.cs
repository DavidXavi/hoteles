using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hoteles.Migrations.SqlServer.Migrations;

/// <inheritdoc />
public partial class _20261209050536_Auditoria : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "auditoria_cambio",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                entidad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                clave = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                accion = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                cambios = table.Column<string>(type: "nvarchar(max)", nullable: false),
                id_usuario = table.Column<int>(type: "int", nullable: false),
                ip = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: true),
                trace_id = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                fecha = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_auditoria_cambio", x => x.id);
            });

        migrationBuilder.CreateIndex(
            name: "ix_auditoria_cambio_entidad_clave",
            table: "auditoria_cambio",
            columns: new[] { "entidad", "clave" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "auditoria_cambio");
    }
}
