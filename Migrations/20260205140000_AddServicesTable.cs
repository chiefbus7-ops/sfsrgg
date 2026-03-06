using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Inspinia.Migrations
{
    /// <inheritdoc />
    public partial class AddServicesTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "services",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    price = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    currency_id = table.Column<int>(type: "integer", nullable: true),
                    price_dollar = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    price_saudi = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    employee_price = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    submit_button_label = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    uniqcode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    link_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    amount_link = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    network_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    amount_account_id = table.Column<int>(type: "integer", nullable: true),
                    commission_account_id = table.Column<int>(type: "integer", nullable: true),
                    extra_amount = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    extra_programming = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    extra_slices = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    detail = table.Column<string>(type: "text", nullable: false),
                    type_display = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    image_path = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    icon_color = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    icon_backcolor = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    text_color = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    text_backcolor = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    icon = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    selected_fields = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_services", x => x.id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "services");
        }
    }
}
