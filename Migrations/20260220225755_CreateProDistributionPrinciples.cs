using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Inspinia.Migrations
{
    /// <inheritdoc />
    public partial class CreateProDistributionPrinciples : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "commission_ratio_groups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    GroupName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    PricingGroupName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    AmountFrom = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    AmountTo = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    Mobile = table.Column<decimal>(type: "numeric(18,4)", nullable: true),
                    Mtn = table.Column<decimal>(type: "numeric(18,4)", nullable: true),
                    Sabafon = table.Column<decimal>(type: "numeric(18,4)", nullable: true),
                    Y = table.Column<decimal>(type: "numeric(18,4)", nullable: true),
                    MobileWholesale = table.Column<decimal>(type: "numeric(18,4)", nullable: true),
                    MtnWholesale = table.Column<decimal>(type: "numeric(18,4)", nullable: true),
                    SabafonWholesale = table.Column<decimal>(type: "numeric(18,4)", nullable: true),
                    LandlineInternet = table.Column<decimal>(type: "numeric(18,4)", nullable: true),
                    Phone = table.Column<decimal>(type: "numeric(18,4)", nullable: true),
                    SabafonSouth = table.Column<decimal>(type: "numeric(18,4)", nullable: true),
                    AdenNet = table.Column<decimal>(type: "numeric(18,4)", nullable: true),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    RatioPercentage = table.Column<decimal>(type: "numeric(18,4)", nullable: false, defaultValue: 0m),
                    CreateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    Status = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    Notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_commission_ratio_groups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "message_formattings",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    message_title = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    message_content = table.Column<string>(type: "text", nullable: false),
                    message_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    update_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_message_formattings", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_crg_group_amount_range",
                table: "commission_ratio_groups",
                columns: new[] { "GroupName", "AmountFrom", "AmountTo" });

            migrationBuilder.CreateIndex(
                name: "idx_message_formattings_title",
                table: "message_formattings",
                column: "message_title");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "commission_ratio_groups");

            migrationBuilder.DropTable(
                name: "message_formattings");
        }
    }
}
