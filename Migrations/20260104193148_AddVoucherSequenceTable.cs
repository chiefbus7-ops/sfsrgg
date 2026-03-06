using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Inspinia.Migrations
{
    /// <inheritdoc />
    public partial class AddVoucherSequenceTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "voucher_sequences",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    VoucherType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    LastNumber = table.Column<int>(type: "integer", nullable: false),
                    LastSequence = table.Column<int>(type: "integer", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_voucher_sequences", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_voucher_sequences_VoucherType",
                table: "voucher_sequences",
                column: "VoucherType",
                unique: true);
            
            // Insert initial voucher sequence data (quote identifiers for case-sensitive columns)
            migrationBuilder.Sql(@"INSERT INTO ""voucher_sequences"" (""VoucherType"", ""LastNumber"", ""LastSequence"", ""UpdatedAt"") VALUES
                ('CREDIT_RECHARGE', 200, 0, NOW()),
                ('CASH_RECHARGE', 100, 0, NOW()),
                ('BANK_DEPOSIT', 50, 0, NOW()),
                ('FINANCIAL_TRANSFER', 70, 0, NOW())");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "voucher_sequences");
        }
    }
}
