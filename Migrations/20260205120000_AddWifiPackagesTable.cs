using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Inspinia.Migrations
{
    /// <inheritdoc />
    public partial class AddWifiPackagesTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "wifi_packages",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    package_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    price = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    category_id = table.Column<int>(type: "integer", nullable: true),
                    connection_id = table.Column<int>(type: "integer", nullable: true),
                    unified_code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    call_code = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    internet = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    sms = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    calls = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    provider_amount_6 = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    provider_binding_6 = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    provider_binding_7 = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    provider_binding_f = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    package_name_f = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    provider_binding_8 = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    main_category = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    convert_to_robot = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    price_increase = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    quantity = table.Column<int>(type: "integer", nullable: false),
                    unit_price = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    excluded_providers = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_by = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    updated_by = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_wifi_packages", x => x.id);
                    table.ForeignKey(
                        name: "FK_wifi_packages_you_categories_category_id",
                        column: x => x.category_id,
                        principalTable: "you_categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "idx_wifi_packages_category",
                table: "wifi_packages",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "idx_wifi_packages_name",
                table: "wifi_packages",
                column: "package_name");

            migrationBuilder.CreateIndex(
                name: "idx_wifi_packages_unified_code",
                table: "wifi_packages",
                column: "unified_code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "wifi_packages");
        }
    }
}
