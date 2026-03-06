using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Inspinia.Migrations
{
    /// <inheritdoc />
    public partial class RefactorCurrencies : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // migrationBuilder.AddColumn<int>(
            //     name: "BoxAccountId",
            //     table: "InsuranceAmounts",
            //     type: "integer",
            //     nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CurrencyId",
                table: "InsuranceAmounts",
                type: "integer",
                nullable: false,
                defaultValue: 1); // Default to 1 (YER_OLD)

            // migrationBuilder.AddColumn<string>(
            //     name: "Statement",
            //     table: "InsuranceAmounts",
            //     type: "text",
            //     nullable: true);

            // Drop the old Currency column
            migrationBuilder.DropColumn(
                name: "Currency",
                table: "InsuranceAmounts");

            migrationBuilder.CreateTable(
                name: "currencies",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    name_ar = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    name_en = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    symbol = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_currencies", x => x.id);
                });

            migrationBuilder.InsertData(
                table: "currencies",
                columns: new[] { "id", "code", "created_at", "is_active", "name_ar", "name_en", "symbol" },
                values: new object[,]
                {
                    { 1, "YER_OLD", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "ريال يمني", "Yemeni Rial (Old)", "﷼" },
                    { 2, "YER_NEW", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "الريال الجديد اليمني", "Yemeni Rial (New)", "﷼" },
                    { 3, "SAR", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "ريال سعودي", "Saudi Riyal", "SAR" },
                    { 4, "USD", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "دولار أمريكي", "US Dollar", "$" }
                });

            // migrationBuilder.CreateIndex(
            //     name: "IX_InsuranceAmounts_BoxAccountId",
            //     table: "InsuranceAmounts",
            //     column: "BoxAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_InsuranceAmounts_CurrencyId",
                table: "InsuranceAmounts",
                column: "CurrencyId");

            migrationBuilder.CreateIndex(
                name: "IX_currencies_code",
                table: "currencies",
                column: "code",
                unique: true);

            // migrationBuilder.AddForeignKey(
            //    name: "FK_InsuranceAmounts_Accounts_BoxAccountId",
            //    table: "InsuranceAmounts",
            //    column: "BoxAccountId",
            //    principalTable: "Accounts",
            //    principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InsuranceAmounts_currencies_CurrencyId",
                table: "InsuranceAmounts",
                column: "CurrencyId",
                principalTable: "currencies",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InsuranceAmounts_Accounts_BoxAccountId",
                table: "InsuranceAmounts");

            migrationBuilder.DropForeignKey(
                name: "FK_InsuranceAmounts_currencies_CurrencyId",
                table: "InsuranceAmounts");

            migrationBuilder.DropTable(
                name: "currencies");

            migrationBuilder.DropIndex(
                name: "IX_InsuranceAmounts_BoxAccountId",
                table: "InsuranceAmounts");

            migrationBuilder.DropIndex(
                name: "IX_InsuranceAmounts_CurrencyId",
                table: "InsuranceAmounts");

            migrationBuilder.DropColumn(
                name: "BoxAccountId",
                table: "InsuranceAmounts");

            migrationBuilder.DropColumn(
                name: "CurrencyId",
                table: "InsuranceAmounts");

            migrationBuilder.DropColumn(
                name: "Statement",
                table: "InsuranceAmounts");
        }
    }
}
