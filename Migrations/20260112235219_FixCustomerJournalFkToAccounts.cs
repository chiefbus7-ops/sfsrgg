using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inspinia.Migrations
{
    /// <inheritdoc />
    public partial class FixCustomerJournalFkToAccounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_customer_journals_accounts_source_id",
                table: "customer_journals");

            migrationBuilder.AddColumn<int>(
                name: "SourceId1",
                table: "customer_journals",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_customer_journals_SourceId1",
                table: "customer_journals",
                column: "SourceId1");

            migrationBuilder.AddForeignKey(
                name: "FK_customer_journals_Accounts_SourceId1",
                table: "customer_journals",
                column: "SourceId1",
                principalTable: "Accounts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_customer_journals_Accounts_source_id",
                table: "customer_journals",
                column: "source_id",
                principalTable: "Accounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_customer_journals_Accounts_SourceId1",
                table: "customer_journals");

            migrationBuilder.DropForeignKey(
                name: "FK_customer_journals_Accounts_source_id",
                table: "customer_journals");

            migrationBuilder.DropIndex(
                name: "IX_customer_journals_SourceId1",
                table: "customer_journals");

            migrationBuilder.DropColumn(
                name: "SourceId1",
                table: "customer_journals");

            migrationBuilder.AddForeignKey(
                name: "FK_customer_journals_accounts_source_id",
                table: "customer_journals",
                column: "source_id",
                principalTable: "accounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
