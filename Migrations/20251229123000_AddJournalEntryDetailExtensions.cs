using Microsoft.EntityFrameworkCore.Migrations;

namespace Glory77.Migrations
{
    public partial class AddJournalEntryDetailExtensions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "VoucherId",
                table: "JournalEntryDetails",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CustomerId",
                table: "JournalEntryDetails",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ExchangeRate",
                table: "JournalEntryDetails",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CostCenter",
                table: "JournalEntryDetails",
                type: "character varying(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LineDescription",
                table: "JournalEntryDetails",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_JournalEntryDetails_VoucherId",
                table: "JournalEntryDetails",
                column: "VoucherId");

            migrationBuilder.CreateIndex(
                name: "IX_JournalEntryDetails_CustomerId",
                table: "JournalEntryDetails",
                column: "CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_JournalEntryDetails_feeding_vouchers_VoucherId",
                table: "JournalEntryDetails",
                column: "VoucherId",
                principalTable: "feeding_vouchers",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_JournalEntryDetails_customers_CustomerId",
                table: "JournalEntryDetails",
                column: "CustomerId",
                principalTable: "customers",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JournalEntryDetails_feeding_vouchers_VoucherId",
                table: "JournalEntryDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_JournalEntryDetails_customers_CustomerId",
                table: "JournalEntryDetails");

            migrationBuilder.DropIndex(
                name: "IX_JournalEntryDetails_VoucherId",
                table: "JournalEntryDetails");

            migrationBuilder.DropIndex(
                name: "IX_JournalEntryDetails_CustomerId",
                table: "JournalEntryDetails");

            migrationBuilder.DropColumn(
                name: "VoucherId",
                table: "JournalEntryDetails");
            
            migrationBuilder.DropColumn(
                name: "CustomerId",
                table: "JournalEntryDetails");

            migrationBuilder.DropColumn(
                name: "ExchangeRate",
                table: "JournalEntryDetails");

            migrationBuilder.DropColumn(
                name: "CostCenter",
                table: "JournalEntryDetails");

            migrationBuilder.DropColumn(
                name: "LineDescription",
                table: "JournalEntryDetails");
        }
    }
}
