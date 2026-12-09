using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Hoteles.Migrations.PostgreSql.Migrations;

/// <inheritdoc />
public partial class _20261209050525_Auditoria : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterDatabase()
            .Annotation("Npgsql:CollationDefinition:sin_mayusculas", "und-u-ks-level2,und-u-ks-level2,icu,False")
            .Annotation("Npgsql:CollationSchemasResolved", true);

        migrationBuilder.AlterColumn<string>(
            name: "nombre",
            table: "hotel",
            type: "character varying(150)",
            maxLength: 150,
            nullable: false,
            collation: "sin_mayusculas",
            oldClrType: typeof(string),
            oldType: "character varying(150)",
            oldMaxLength: 150);

        migrationBuilder.AlterColumn<string>(
            name: "direccion",
            table: "hotel",
            type: "character varying(250)",
            maxLength: 250,
            nullable: false,
            collation: "sin_mayusculas",
            oldClrType: typeof(string),
            oldType: "character varying(250)",
            oldMaxLength: 250);

        migrationBuilder.AlterColumn<string>(
            name: "ruc",
            table: "empresa",
            type: "character(11)",
            fixedLength: true,
            maxLength: 11,
            nullable: false,
            collation: "sin_mayusculas",
            oldClrType: typeof(string),
            oldType: "character(11)",
            oldFixedLength: true,
            oldMaxLength: 11);

        migrationBuilder.AlterColumn<string>(
            name: "razon_social",
            table: "empresa",
            type: "character varying(200)",
            maxLength: 200,
            nullable: false,
            collation: "sin_mayusculas",
            oldClrType: typeof(string),
            oldType: "character varying(200)",
            oldMaxLength: 200);

        migrationBuilder.AlterColumn<string>(
            name: "nombre",
            table: "cuenta",
            type: "character varying(150)",
            maxLength: 150,
            nullable: false,
            collation: "sin_mayusculas",
            oldClrType: typeof(string),
            oldType: "character varying(150)",
            oldMaxLength: 150);

        migrationBuilder.CreateTable(
            name: "auditoria_cambio",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                entidad = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, collation: "sin_mayusculas"),
                clave = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, collation: "sin_mayusculas"),
                accion = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, collation: "sin_mayusculas"),
                cambios = table.Column<string>(type: "text", nullable: false, collation: "sin_mayusculas"),
                id_usuario = table.Column<int>(type: "integer", nullable: false),
                ip = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: true, collation: "sin_mayusculas"),
                trace_id = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true, collation: "sin_mayusculas"),
                fecha = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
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

        migrationBuilder.AlterColumn<string>(
            name: "nombre",
            table: "hotel",
            type: "character varying(150)",
            maxLength: 150,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(150)",
            oldMaxLength: 150,
            oldCollation: "sin_mayusculas");

        migrationBuilder.AlterColumn<string>(
            name: "direccion",
            table: "hotel",
            type: "character varying(250)",
            maxLength: 250,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(250)",
            oldMaxLength: 250,
            oldCollation: "sin_mayusculas");

        migrationBuilder.AlterColumn<string>(
            name: "ruc",
            table: "empresa",
            type: "character(11)",
            fixedLength: true,
            maxLength: 11,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character(11)",
            oldFixedLength: true,
            oldMaxLength: 11,
            oldCollation: "sin_mayusculas");

        migrationBuilder.AlterColumn<string>(
            name: "razon_social",
            table: "empresa",
            type: "character varying(200)",
            maxLength: 200,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(200)",
            oldMaxLength: 200,
            oldCollation: "sin_mayusculas");

        migrationBuilder.AlterColumn<string>(
            name: "nombre",
            table: "cuenta",
            type: "character varying(150)",
            maxLength: 150,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(150)",
            oldMaxLength: 150,
            oldCollation: "sin_mayusculas");

        // Al final: la collation solo se puede borrar cuando ninguna columna la usa.
        migrationBuilder.AlterDatabase()
            .OldAnnotation("Npgsql:CollationDefinition:sin_mayusculas", "und-u-ks-level2,und-u-ks-level2,icu,False")
            .OldAnnotation("Npgsql:CollationSchemasResolved", true);
    }
}
