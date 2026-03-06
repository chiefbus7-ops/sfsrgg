using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Inspinia.Migrations
{
    public partial class AddMerchantCategoriesTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "merchant_categories",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    item_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    extra_numbers = table.Column<string>(type: "text", nullable: true),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    default_sale_price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    default_purchase_price = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    network_id = table.Column<int>(type: "integer", nullable: true),
                    service_id = table.Column<long>(type: "bigint", nullable: true),
                    item_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    date_based = table.Column<bool>(type: "boolean", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_merchant_categories", x => x.id);
                    table.ForeignKey(
                        name: "FK_merchant_categories_system_connection_networks_network_id",
                        column: x => x.network_id,
                        principalTable: "system_connection_networks",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_merchant_categories_services_service_id",
                        column: x => x.service_id,
                        principalTable: "services",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_merchant_categories_item_number",
                table: "merchant_categories",
                column: "item_number");

            migrationBuilder.CreateIndex(
                name: "ix_merchant_categories_name",
                table: "merchant_categories",
                column: "name");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "merchant_categories");
        }
    }
}
