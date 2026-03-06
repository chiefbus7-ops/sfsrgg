using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inspinia.Migrations
{
    /// <inheritdoc />
    public partial class FixCustomerJournalRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_customer_journals_accounts_SourceId1",
                table: "customer_journals");

            migrationBuilder.DropForeignKey(
                name: "FK_customer_journals_currencies_CurrencyId1",
                table: "customer_journals");

            migrationBuilder.DropForeignKey(
                name: "FK_customer_journals_customers_CustomerId1",
                table: "customer_journals");

            migrationBuilder.DropIndex(
                name: "IX_customer_journals_CurrencyId1",
                table: "customer_journals");

            migrationBuilder.DropIndex(
                name: "IX_customer_journals_CustomerId1",
                table: "customer_journals");

            migrationBuilder.DropIndex(
                name: "IX_customer_journals_SourceId1",
                table: "customer_journals");

            migrationBuilder.DropColumn(
                name: "CurrencyId1",
                table: "customer_journals");

            migrationBuilder.DropColumn(
                name: "CustomerId1",
                table: "customer_journals");

            migrationBuilder.DropColumn(
                name: "SourceId1",
                table: "customer_journals");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CurrencyId1",
                table: "customer_journals",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CustomerId1",
                table: "customer_journals",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SourceId1",
                table: "customer_journals",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_customer_journals_CurrencyId1",
                table: "customer_journals",
                column: "CurrencyId1");

            migrationBuilder.CreateIndex(
                name: "IX_customer_journals_CustomerId1",
                table: "customer_journals",
                column: "CustomerId1");

            migrationBuilder.CreateIndex(
                name: "IX_customer_journals_SourceId1",
                table: "customer_journals",
                column: "SourceId1");

            migrationBuilder.AddForeignKey(
                name: "FK_customer_journals_accounts_SourceId1",
                table: "customer_journals",
                column: "SourceId1",
                principalTable: "accounts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_customer_journals_currencies_CurrencyId1",
                table: "customer_journals",
                column: "CurrencyId1",
                principalTable: "currencies",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_customer_journals_customers_CustomerId1",
                table: "customer_journals",
                column: "CustomerId1",
                principalTable: "customers",
                principalColumn: "Id");
        }
    }
}
