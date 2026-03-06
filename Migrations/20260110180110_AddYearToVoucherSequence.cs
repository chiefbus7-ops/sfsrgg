using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Inspinia.Migrations
{
    /// <inheritdoc />
    public partial class AddYearToVoucherSequence : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_voucher_sequences_VoucherType",
                table: "voucher_sequences");

            migrationBuilder.AddColumn<int>(
                name: "Year",
                table: "voucher_sequences",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "discount_voucher_details",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    discount_voucher_id = table.Column<int>(type: "integer", nullable: false),
                    account_id = table.Column<int>(type: "integer", nullable: false),
                    debit = table.Column<decimal>(type: "numeric", nullable: false),
                    credit = table.Column<decimal>(type: "numeric", nullable: false),
                    currency = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    statement = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_discount_voucher_details", x => x.id);
                    table.ForeignKey(
                        name: "FK_discount_voucher_details_discount_vouchers_discount_voucher~",
                        column: x => x.discount_voucher_id,
                        principalTable: "discount_vouchers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_voucher_sequences_VoucherType_Year",
                table: "voucher_sequences",
                columns: new[] { "VoucherType", "Year" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_discount_voucher_details_discount_voucher_id",
                table: "discount_voucher_details",
                column: "discount_voucher_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "discount_voucher_details");

            migrationBuilder.DropIndex(
                name: "IX_voucher_sequences_VoucherType_Year",
                table: "voucher_sequences");

            migrationBuilder.DropColumn(
                name: "Year",
                table: "voucher_sequences");

            migrationBuilder.CreateIndex(
                name: "IX_voucher_sequences_VoucherType",
                table: "voucher_sequences",
                column: "VoucherType",
                unique: true);
        }
    }
}
