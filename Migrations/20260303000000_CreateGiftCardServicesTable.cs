using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Inspinia.Migrations
{
    /// <inheritdoc />
    public partial class CreateGiftCardServicesTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GiftCardServices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CategoryName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    CategoryPrice = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    CategoryPriceUSD = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    Service = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    UnifiedLinkNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    LinkNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    LinkAmount = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiftCardServices", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GiftCardServices_CategoryName",
                table: "GiftCardServices",
                column: "CategoryName");

            migrationBuilder.CreateIndex(
                name: "IX_GiftCardServices_Service",
                table: "GiftCardServices",
                column: "Service");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GiftCardServices");
        }
    }
}
