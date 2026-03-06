using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Inspinia.Migrations
{
    /// <inheritdoc />
    public partial class AddVoucherTablesOnly : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Currency",
                table: "JournalEntryDetails",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AccountId1",
                table: "JournalEntryDetails",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CostCenter",
                table: "JournalEntryDetails",
                type: "character varying(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CustomerId",
                table: "JournalEntryDetails",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CustomerId1",
                table: "JournalEntryDetails",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ExchangeRate",
                table: "JournalEntryDetails",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "JournalEntryId1",
                table: "JournalEntryDetails",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LineDescription",
                table: "JournalEntryDetails",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VoucherId",
                table: "JournalEntryDetails",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VoucherId1",
                table: "JournalEntryDetails",
                type: "integer",
                nullable: true);

            migrationBuilder.Sql("ALTER TABLE \"InsuranceAmounts\" ADD COLUMN IF NOT EXISTS \"ExchangeId\" integer;");

            migrationBuilder.CreateTable(
                name: "currency_exchanges",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ReferenceType = table.Column<string>(type: "text", nullable: true),
                    ReferenceId = table.Column<int>(type: "integer", nullable: true),
                    FromCurrencyId = table.Column<int>(type: "integer", nullable: false),
                    ToCurrencyId = table.Column<int>(type: "integer", nullable: false),
                    ForeignAmount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    ExchangeRate = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    LocalAmount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    ExchangeAccountId = table.Column<int>(type: "integer", nullable: true),
                    ExchangeDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_currency_exchanges", x => x.Id);
                    table.ForeignKey(
                        name: "FK_currency_exchanges_Accounts_ExchangeAccountId",
                        column: x => x.ExchangeAccountId,
                        principalTable: "Accounts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_currency_exchanges_currencies_FromCurrencyId",
                        column: x => x.FromCurrencyId,
                        principalTable: "currencies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_currency_exchanges_currencies_ToCurrencyId",
                        column: x => x.ToCurrencyId,
                        principalTable: "currencies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "exchange_rates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FromCurrencyId = table.Column<int>(type: "integer", nullable: false),
                    ToCurrencyId = table.Column<int>(type: "integer", nullable: false),
                    Rate = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    RateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Source = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_exchange_rates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_exchange_rates_currencies_FromCurrencyId",
                        column: x => x.FromCurrencyId,
                        principalTable: "currencies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_exchange_rates_currencies_ToCurrencyId",
                        column: x => x.ToCurrencyId,
                        principalTable: "currencies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "vouchers",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    voucher_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    sequence = table.Column<int>(type: "integer", nullable: false),
                    voucher_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    voucher_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    reference = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    statement = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    created_by = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_vouchers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "voucher_entries",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    voucher_id = table.Column<int>(type: "integer", nullable: false),
                    account_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    account_id = table.Column<int>(type: "integer", nullable: false),
                    customer_id = table.Column<int>(type: "integer", nullable: true),
                    debit = table.Column<decimal>(type: "numeric", nullable: false),
                    credit = table.Column<decimal>(type: "numeric", nullable: false),
                    currency = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    exchange_rate = table.Column<decimal>(type: "numeric", nullable: false),
                    cost_center = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    statement = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_voucher_entries", x => x.id);
                    table.ForeignKey(
                        name: "FK_voucher_entries_vouchers_voucher_id",
                        column: x => x.voucher_id,
                        principalTable: "vouchers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_JournalEntryDetails_AccountId1",
                table: "JournalEntryDetails",
                column: "AccountId1");

            migrationBuilder.CreateIndex(
                name: "IX_JournalEntryDetails_CustomerId",
                table: "JournalEntryDetails",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_JournalEntryDetails_CustomerId1",
                table: "JournalEntryDetails",
                column: "CustomerId1");

            migrationBuilder.CreateIndex(
                name: "IX_JournalEntryDetails_JournalEntryId1",
                table: "JournalEntryDetails",
                column: "JournalEntryId1");

            migrationBuilder.CreateIndex(
                name: "IX_JournalEntryDetails_VoucherId",
                table: "JournalEntryDetails",
                column: "VoucherId");

            migrationBuilder.CreateIndex(
                name: "IX_JournalEntryDetails_VoucherId1",
                table: "JournalEntryDetails",
                column: "VoucherId1");

            migrationBuilder.Sql("CREATE INDEX IF NOT EXISTS \"IX_InsuranceAmounts_ExchangeId\" ON \"InsuranceAmounts\" (\"ExchangeId\");");

            migrationBuilder.CreateIndex(
                name: "IX_currency_exchanges_ExchangeAccountId",
                table: "currency_exchanges",
                column: "ExchangeAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_currency_exchanges_FromCurrencyId",
                table: "currency_exchanges",
                column: "FromCurrencyId");

            migrationBuilder.CreateIndex(
                name: "IX_currency_exchanges_ToCurrencyId",
                table: "currency_exchanges",
                column: "ToCurrencyId");

            migrationBuilder.CreateIndex(
                name: "IX_exchange_rates_FromCurrencyId",
                table: "exchange_rates",
                column: "FromCurrencyId");

            migrationBuilder.CreateIndex(
                name: "IX_exchange_rates_ToCurrencyId",
                table: "exchange_rates",
                column: "ToCurrencyId");

            migrationBuilder.CreateIndex(
                name: "IX_voucher_entries_voucher_id",
                table: "voucher_entries",
                column: "voucher_id");

            migrationBuilder.Sql(@"
DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint 
        WHERE conname = 'FK_InsuranceAmounts_currency_exchanges_ExchangeId'
    ) THEN
        ALTER TABLE ""InsuranceAmounts""
        ADD CONSTRAINT ""FK_InsuranceAmounts_currency_exchanges_ExchangeId""
        FOREIGN KEY (""ExchangeId"") REFERENCES ""currency_exchanges""(""Id"");
    END IF;
END $$;");

            migrationBuilder.AddForeignKey(
                name: "FK_JournalEntryDetails_Accounts_AccountId1",
                table: "JournalEntryDetails",
                column: "AccountId1",
                principalTable: "Accounts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_JournalEntryDetails_JournalEntries_JournalEntryId1",
                table: "JournalEntryDetails",
                column: "JournalEntryId1",
                principalTable: "JournalEntries",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_JournalEntryDetails_customers_CustomerId",
                table: "JournalEntryDetails",
                column: "CustomerId",
                principalTable: "customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_JournalEntryDetails_customers_CustomerId1",
                table: "JournalEntryDetails",
                column: "CustomerId1",
                principalTable: "customers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_JournalEntryDetails_feeding_vouchers_VoucherId",
                table: "JournalEntryDetails",
                column: "VoucherId",
                principalTable: "feeding_vouchers",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_JournalEntryDetails_feeding_vouchers_VoucherId1",
                table: "JournalEntryDetails",
                column: "VoucherId1",
                principalTable: "feeding_vouchers",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InsuranceAmounts_currency_exchanges_ExchangeId",
                table: "InsuranceAmounts");

            migrationBuilder.DropForeignKey(
                name: "FK_JournalEntryDetails_Accounts_AccountId1",
                table: "JournalEntryDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_JournalEntryDetails_JournalEntries_JournalEntryId1",
                table: "JournalEntryDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_JournalEntryDetails_customers_CustomerId",
                table: "JournalEntryDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_JournalEntryDetails_customers_CustomerId1",
                table: "JournalEntryDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_JournalEntryDetails_feeding_vouchers_VoucherId",
                table: "JournalEntryDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_JournalEntryDetails_feeding_vouchers_VoucherId1",
                table: "JournalEntryDetails");

            migrationBuilder.DropTable(
                name: "currency_exchanges");

            migrationBuilder.DropTable(
                name: "exchange_rates");

            migrationBuilder.DropTable(
                name: "voucher_entries");

            migrationBuilder.DropTable(
                name: "vouchers");

            migrationBuilder.DropIndex(
                name: "IX_JournalEntryDetails_AccountId1",
                table: "JournalEntryDetails");

            migrationBuilder.DropIndex(
                name: "IX_JournalEntryDetails_CustomerId",
                table: "JournalEntryDetails");

            migrationBuilder.DropIndex(
                name: "IX_JournalEntryDetails_CustomerId1",
                table: "JournalEntryDetails");

            migrationBuilder.DropIndex(
                name: "IX_JournalEntryDetails_JournalEntryId1",
                table: "JournalEntryDetails");

            migrationBuilder.DropIndex(
                name: "IX_JournalEntryDetails_VoucherId",
                table: "JournalEntryDetails");

            migrationBuilder.DropIndex(
                name: "IX_JournalEntryDetails_VoucherId1",
                table: "JournalEntryDetails");

            migrationBuilder.DropIndex(
                name: "IX_InsuranceAmounts_ExchangeId",
                table: "InsuranceAmounts");

            migrationBuilder.DropColumn(
                name: "AccountId1",
                table: "JournalEntryDetails");

            migrationBuilder.DropColumn(
                name: "CostCenter",
                table: "JournalEntryDetails");

            migrationBuilder.DropColumn(
                name: "CustomerId",
                table: "JournalEntryDetails");

            migrationBuilder.DropColumn(
                name: "CustomerId1",
                table: "JournalEntryDetails");

            migrationBuilder.DropColumn(
                name: "ExchangeRate",
                table: "JournalEntryDetails");

            migrationBuilder.DropColumn(
                name: "JournalEntryId1",
                table: "JournalEntryDetails");

            migrationBuilder.DropColumn(
                name: "LineDescription",
                table: "JournalEntryDetails");

            migrationBuilder.DropColumn(
                name: "VoucherId",
                table: "JournalEntryDetails");

            migrationBuilder.DropColumn(
                name: "VoucherId1",
                table: "JournalEntryDetails");

            migrationBuilder.DropColumn(
                name: "ExchangeId",
                table: "InsuranceAmounts");

            migrationBuilder.AlterColumn<string>(
                name: "Currency",
                table: "JournalEntryDetails",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldNullable: true);
        }
    }
}
