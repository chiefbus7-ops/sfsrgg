using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inspinia.Migrations
{
    /// <inheritdoc />
    public partial class RemoveBranchAccount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Branches_Accounts_AccountId",
                table: "Branches");

            migrationBuilder.DropIndex(
                name: "IX_Branches_AccountId",
                table: "Branches");

            migrationBuilder.DropColumn(
                name: "AccountId",
                table: "Branches");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AccountId",
                table: "Branches",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Branches_AccountId",
                table: "Branches",
                column: "AccountId");

            migrationBuilder.AddForeignKey(
                name: "FK_Branches_Accounts_AccountId",
                table: "Branches",
                column: "AccountId",
                principalTable: "Accounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
