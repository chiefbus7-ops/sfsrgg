using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Inspinia.Migrations
{
    /// <inheritdoc />
    public partial class CreateCustomerJournals : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CustomerJournals_customers_CustomerId",
                table: "CustomerJournals");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CustomerJournals",
                table: "CustomerJournals");

            migrationBuilder.RenameTable(
                name: "CustomerJournals",
                newName: "customer_journals");

            migrationBuilder.RenameColumn(
                name: "Note",
                table: "customer_journals",
                newName: "note");

            migrationBuilder.RenameColumn(
                name: "Debit",
                table: "customer_journals",
                newName: "debit");

            migrationBuilder.RenameColumn(
                name: "Credit",
                table: "customer_journals",
                newName: "credit");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "customer_journals",
                newName: "updated_at");

            migrationBuilder.RenameColumn(
                name: "SourceId",
                table: "customer_journals",
                newName: "source_id");

            migrationBuilder.RenameColumn(
                name: "Date",
                table: "customer_journals",
                newName: "journal_date");

            migrationBuilder.RenameColumn(
                name: "CustomerId",
                table: "customer_journals",
                newName: "customer_id");

            migrationBuilder.RenameColumn(
                name: "CurrencyId",
                table: "customer_journals",
                newName: "currency_id");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "customer_journals",
                newName: "created_at");

            migrationBuilder.RenameIndex(
                name: "IX_CustomerJournals_CustomerId",
                table: "customer_journals",
                newName: "idx_customer_journals_customer");

            migrationBuilder.AlterColumn<string>(
                name: "note",
                table: "customer_journals",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<decimal>(
                name: "debit",
                table: "customer_journals",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            migrationBuilder.AlterColumn<decimal>(
                name: "credit",
                table: "customer_journals",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                table: "customer_journals",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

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

            migrationBuilder.AddColumn<string>(
                name: "created_by",
                table: "customer_journals",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_customer_journals",
                table: "customer_journals",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "accounts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AccountNumber = table.Column<string>(type: "text", nullable: true),
                    AccountName = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_accounts", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "idx_customer_journals_currency",
                table: "customer_journals",
                column: "currency_id");

            migrationBuilder.CreateIndex(
                name: "idx_customer_journals_date",
                table: "customer_journals",
                column: "journal_date");

            migrationBuilder.CreateIndex(
                name: "idx_customer_journals_source",
                table: "customer_journals",
                column: "source_id");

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

            migrationBuilder.AddCheckConstraint(
                name: "chk_credit_debit",
                table: "customer_journals",
                sql: "credit >= 0 AND debit >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "chk_not_both_zero",
                table: "customer_journals",
                sql: "credit <> 0 OR debit <> 0");

            migrationBuilder.AddForeignKey(
                name: "FK_customer_journals_accounts_SourceId1",
                table: "customer_journals",
                column: "SourceId1",
                principalTable: "accounts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_customer_journals_accounts_source_id",
                table: "customer_journals",
                column: "source_id",
                principalTable: "accounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_customer_journals_currencies_CurrencyId1",
                table: "customer_journals",
                column: "CurrencyId1",
                principalTable: "currencies",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_customer_journals_currencies_currency_id",
                table: "customer_journals",
                column: "currency_id",
                principalTable: "currencies",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_customer_journals_customers_CustomerId1",
                table: "customer_journals",
                column: "CustomerId1",
                principalTable: "customers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_customer_journals_customers_customer_id",
                table: "customer_journals",
                column: "customer_id",
                principalTable: "customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_customer_journals_accounts_SourceId1",
                table: "customer_journals");

            migrationBuilder.DropForeignKey(
                name: "FK_customer_journals_accounts_source_id",
                table: "customer_journals");

            migrationBuilder.DropForeignKey(
                name: "FK_customer_journals_currencies_CurrencyId1",
                table: "customer_journals");

            migrationBuilder.DropForeignKey(
                name: "FK_customer_journals_currencies_currency_id",
                table: "customer_journals");

            migrationBuilder.DropForeignKey(
                name: "FK_customer_journals_customers_CustomerId1",
                table: "customer_journals");

            migrationBuilder.DropForeignKey(
                name: "FK_customer_journals_customers_customer_id",
                table: "customer_journals");

            migrationBuilder.DropTable(
                name: "accounts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_customer_journals",
                table: "customer_journals");

            migrationBuilder.DropIndex(
                name: "idx_customer_journals_currency",
                table: "customer_journals");

            migrationBuilder.DropIndex(
                name: "idx_customer_journals_date",
                table: "customer_journals");

            migrationBuilder.DropIndex(
                name: "idx_customer_journals_source",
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

            migrationBuilder.DropCheckConstraint(
                name: "chk_credit_debit",
                table: "customer_journals");

            migrationBuilder.DropCheckConstraint(
                name: "chk_not_both_zero",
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

            migrationBuilder.DropColumn(
                name: "created_by",
                table: "customer_journals");

            migrationBuilder.RenameTable(
                name: "customer_journals",
                newName: "CustomerJournals");

            migrationBuilder.RenameColumn(
                name: "note",
                table: "CustomerJournals",
                newName: "Note");

            migrationBuilder.RenameColumn(
                name: "debit",
                table: "CustomerJournals",
                newName: "Debit");

            migrationBuilder.RenameColumn(
                name: "credit",
                table: "CustomerJournals",
                newName: "Credit");

            migrationBuilder.RenameColumn(
                name: "updated_at",
                table: "CustomerJournals",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "source_id",
                table: "CustomerJournals",
                newName: "SourceId");

            migrationBuilder.RenameColumn(
                name: "journal_date",
                table: "CustomerJournals",
                newName: "Date");

            migrationBuilder.RenameColumn(
                name: "customer_id",
                table: "CustomerJournals",
                newName: "CustomerId");

            migrationBuilder.RenameColumn(
                name: "currency_id",
                table: "CustomerJournals",
                newName: "CurrencyId");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "CustomerJournals",
                newName: "CreatedAt");

            migrationBuilder.RenameIndex(
                name: "idx_customer_journals_customer",
                table: "CustomerJournals",
                newName: "IX_CustomerJournals_CustomerId");

            migrationBuilder.AlterColumn<string>(
                name: "Note",
                table: "CustomerJournals",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Debit",
                table: "CustomerJournals",
                type: "numeric",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldDefaultValue: 0m);

            migrationBuilder.AlterColumn<decimal>(
                name: "Credit",
                table: "CustomerJournals",
                type: "numeric",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldDefaultValue: 0m);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "CustomerJournals",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CustomerJournals",
                table: "CustomerJournals",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerJournals_customers_CustomerId",
                table: "CustomerJournals",
                column: "CustomerId",
                principalTable: "customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
