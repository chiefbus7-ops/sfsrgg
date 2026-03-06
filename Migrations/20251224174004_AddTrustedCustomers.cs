using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Inspinia.Migrations
{
    /// <inheritdoc />
    public partial class AddTrustedCustomers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "created_by",
                table: "feeding_vouchers",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "AccountId",
                table: "Branches",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "TrustedCustomers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CustomerId = table.Column<int>(type: "integer", nullable: false),
                    RegNo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    RegType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    RegDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RegPlace = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    BirthDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PicFront = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    PicBack = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    PicSelfie = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrustedCustomers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrustedCustomers_customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Branches_AccountId",
                table: "Branches",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_TrustedCustomers_CustomerId",
                table: "TrustedCustomers",
                column: "CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Branches_Accounts_AccountId",
                table: "Branches",
                column: "AccountId",
                principalTable: "Accounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Branches_Accounts_AccountId",
                table: "Branches");

            migrationBuilder.DropTable(
                name: "TrustedCustomers");

            migrationBuilder.DropIndex(
                name: "IX_Branches_AccountId",
                table: "Branches");

            migrationBuilder.DropColumn(
                name: "created_by",
                table: "feeding_vouchers");

            migrationBuilder.AlterColumn<int>(
                name: "AccountId",
                table: "Branches",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");
        }
    }
}
