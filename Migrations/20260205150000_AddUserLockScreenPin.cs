using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inspinia.Migrations
{
    /// <inheritdoc />
    public partial class AddUserLockScreenPin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LockScreenPinHash",
                table: "Users",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LockScreenPinHash",
                table: "Users");
        }
    }
}
