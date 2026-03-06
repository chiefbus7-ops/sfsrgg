using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inspinia.Migrations
{
    /// <inheritdoc />
    public partial class RenameTrustedCustomersLowerAndTimestamp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TrustedCustomers_customers_CustomerId",
                table: "TrustedCustomers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TrustedCustomers",
                table: "TrustedCustomers");

            migrationBuilder.RenameTable(
                name: "TrustedCustomers",
                newName: "trusted_customers");

            migrationBuilder.RenameIndex(
                name: "IX_TrustedCustomers_CustomerId",
                table: "trusted_customers",
                newName: "IX_trusted_customers_CustomerId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_trusted_customers",
                table: "trusted_customers",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_trusted_customers_customers_CustomerId",
                table: "trusted_customers",
                column: "CustomerId",
                principalTable: "customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_trusted_customers_customers_CustomerId",
                table: "trusted_customers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_trusted_customers",
                table: "trusted_customers");

            migrationBuilder.RenameTable(
                name: "trusted_customers",
                newName: "TrustedCustomers");

            migrationBuilder.RenameIndex(
                name: "IX_trusted_customers_CustomerId",
                table: "TrustedCustomers",
                newName: "IX_TrustedCustomers_CustomerId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TrustedCustomers",
                table: "TrustedCustomers",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TrustedCustomers_customers_CustomerId",
                table: "TrustedCustomers",
                column: "CustomerId",
                principalTable: "customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
