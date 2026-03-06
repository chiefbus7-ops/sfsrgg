using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Inspinia.Migrations
{
    /// <inheritdoc />
    public partial class AddBaqatWifiTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "baqat_wifi",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    package_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    price = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    unified_code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    call_code = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    quantity = table.Column<int>(type: "integer", nullable: false),
                    unit_price = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    sms = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    calls = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    internet = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_baqat_wifi", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "idx_baqat_wifi_name",
                table: "baqat_wifi",
                column: "package_name");

            migrationBuilder.CreateIndex(
                name: "idx_baqat_wifi_unified_code",
                table: "baqat_wifi",
                column: "unified_code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "baqat_wifi");
        }
    }
}
