using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

namespace Glory77.Migrations
{
    public partial class AddCommissionRatioGroupsTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "commission_ratio_groups",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", Npgsql.EntityFrameworkCore.PostgreSQL.Metadata.NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    GroupName = table.Column<string>(maxLength: 200, nullable: false),
                    PricingGroupName = table.Column<string>(maxLength: 200, nullable: true),
                    AmountFrom = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AmountTo = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Mobile = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    Mtn = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    Sabafon = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    Y = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    MobileWholesale = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    MtnWholesale = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    SabafonWholesale = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    LandlineInternet = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    Phone = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    SabafonSouth = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    AdenNet = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    Description = table.Column<string>(maxLength: 1000, nullable: true),
                    RatioPercentage = table.Column<decimal>(type: "decimal(18,4)", nullable: false, defaultValue: 0m),
                    CreateDate = table.Column<DateTime>(nullable: false, defaultValueSql: "NOW()"),
                    UpdateDate = table.Column<DateTime>(nullable: false, defaultValueSql: "NOW()"),
                    Status = table.Column<int>(nullable: false, defaultValue: 1),
                    Notes = table.Column<string>(maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_commission_ratio_groups", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_crg_group_amount_range",
                table: "commission_ratio_groups",
                columns: new[] { "GroupName", "AmountFrom", "AmountTo" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "commission_ratio_groups");
        }
    }
}
