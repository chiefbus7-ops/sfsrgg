using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Inspinia.Migrations
{
    /// <inheritdoc />
    public partial class AddPricingRatiosByAmount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "pricing_ratios_by_amount",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    group_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    service_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    network = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    min_amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    max_amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    mobile = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    you = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    you_packages = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    safafon = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    wifi = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    mobile_wholesale = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    you_wholesale = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    safafon_wholesale = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    internet = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    landline = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    mobile_recharge = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    money_transfer = table.Column<decimal>(type: "numeric(18,4)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pricing_ratios_by_amount", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "you_categories",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    category = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    price = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    binding_amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    provider_binding_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    robot_flag = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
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
                    table.PrimaryKey("PK_you_categories", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "you_packages",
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
                    updated_by = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    CategoryId1 = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_you_packages", x => x.id);
                    table.ForeignKey(
                        name: "FK_you_packages_you_categories_CategoryId1",
                        column: x => x.CategoryId1,
                        principalTable: "you_categories",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_you_packages_you_categories_category_id",
                        column: x => x.category_id,
                        principalTable: "you_categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "idx_pricing_ratios_group",
                table: "pricing_ratios_by_amount",
                column: "group_name");

            migrationBuilder.CreateIndex(
                name: "idx_pricing_ratios_network",
                table: "pricing_ratios_by_amount",
                column: "network");

            migrationBuilder.CreateIndex(
                name: "idx_pricing_ratios_service",
                table: "pricing_ratios_by_amount",
                column: "service_name");

            migrationBuilder.CreateIndex(
                name: "idx_you_categories_category",
                table: "you_categories",
                column: "category");

            migrationBuilder.CreateIndex(
                name: "idx_you_packages_category",
                table: "you_packages",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "idx_you_packages_name",
                table: "you_packages",
                column: "package_name");

            migrationBuilder.CreateIndex(
                name: "idx_you_packages_unified_code",
                table: "you_packages",
                column: "unified_code");

            migrationBuilder.CreateIndex(
                name: "IX_you_packages_CategoryId1",
                table: "you_packages",
                column: "CategoryId1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "pricing_ratios_by_amount");

            migrationBuilder.DropTable(
                name: "you_packages");

            migrationBuilder.DropTable(
                name: "you_categories");
        }
    }
}
