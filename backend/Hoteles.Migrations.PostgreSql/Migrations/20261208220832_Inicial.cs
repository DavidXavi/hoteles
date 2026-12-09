using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Hoteles.Migrations.PostgreSql.Migrations;

/// <inheritdoc />
public partial class _20261208220832_Inicial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "cuenta",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                nombre = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                activo = table.Column<bool>(type: "boolean", nullable: false),
                usuario_crea = table.Column<int>(type: "integer", nullable: false),
                fecha_crea = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                usuario_edita = table.Column<int>(type: "integer", nullable: true),
                fecha_edita = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_cuenta", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "empresa",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                id_cuenta = table.Column<int>(type: "integer", nullable: false),
                ruc = table.Column<string>(type: "character(11)", fixedLength: true, maxLength: 11, nullable: false),
                razon_social = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                activo = table.Column<bool>(type: "boolean", nullable: false),
                usuario_crea = table.Column<int>(type: "integer", nullable: false),
                fecha_crea = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                usuario_edita = table.Column<int>(type: "integer", nullable: true),
                fecha_edita = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_empresa", x => x.id);
                table.UniqueConstraint("ak_empresa_id_id_cuenta", x => new { x.id, x.id_cuenta });
                table.ForeignKey(
                    name: "fk_empresa_cuenta_id_cuenta",
                    column: x => x.id_cuenta,
                    principalTable: "cuenta",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "hotel",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                id_cuenta = table.Column<int>(type: "integer", nullable: false),
                id_empresa = table.Column<int>(type: "integer", nullable: false),
                nombre = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                direccion = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                activo = table.Column<bool>(type: "boolean", nullable: false),
                usuario_crea = table.Column<int>(type: "integer", nullable: false),
                fecha_crea = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                usuario_edita = table.Column<int>(type: "integer", nullable: true),
                fecha_edita = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_hotel", x => x.id);
                table.ForeignKey(
                    name: "fk_hotel_empresa_id_empresa_id_cuenta",
                    columns: x => new { x.id_empresa, x.id_cuenta },
                    principalTable: "empresa",
                    principalColumns: new[] { "id", "id_cuenta" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "ix_empresa_id_cuenta",
            table: "empresa",
            column: "id_cuenta");

        migrationBuilder.CreateIndex(
            name: "ix_empresa_ruc",
            table: "empresa",
            column: "ruc",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_hotel_id_cuenta_nombre",
            table: "hotel",
            columns: new[] { "id_cuenta", "nombre" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_hotel_id_empresa_id_cuenta",
            table: "hotel",
            columns: new[] { "id_empresa", "id_cuenta" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "hotel");

        migrationBuilder.DropTable(
            name: "empresa");

        migrationBuilder.DropTable(
            name: "cuenta");
    }
}
