using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inspinia.Migrations
{
    /// <inheritdoc />
    public partial class UpdateEmployeeJournalSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CurrencyId",
                table: "EmployeeJournals");

            migrationBuilder.DropColumn(
                name: "SourceId",
                table: "EmployeeJournals");

            migrationBuilder.DropColumn(
                name: "currency",
                table: "account_transfers");

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "EmployeeJournals",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "DepositAmount",
                table: "EmployeeJournals",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeposit",
                table: "EmployeeJournals",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.Sql(@"
                DO $$
                BEGIN
                    IF NOT EXISTS (
                        SELECT 1 FROM information_schema.columns 
                        WHERE table_name = 'accounting_entries' AND column_name = 'amount_in_words'
                    ) THEN
                        ALTER TABLE accounting_entries ADD COLUMN amount_in_words character varying(1000);
                    END IF;
                    IF NOT EXISTS (
                        SELECT 1 FROM information_schema.columns 
                        WHERE table_name = 'accounting_entries' AND column_name = 'from_currency'
                    ) THEN
                        ALTER TABLE accounting_entries ADD COLUMN from_currency character varying(50);
                    END IF;
                    IF NOT EXISTS (
                        SELECT 1 FROM information_schema.columns 
                        WHERE table_name = 'accounting_entries' AND column_name = 'fx_equivalent'
                    ) THEN
                        ALTER TABLE accounting_entries ADD COLUMN fx_equivalent numeric;
                    END IF;
                    IF NOT EXISTS (
                        SELECT 1 FROM information_schema.columns 
                        WHERE table_name = 'accounting_entries' AND column_name = 'fx_rate'
                    ) THEN
                        ALTER TABLE accounting_entries ADD COLUMN fx_rate numeric;
                    END IF;
                    IF NOT EXISTS (
                        SELECT 1 FROM information_schema.columns 
                        WHERE table_name = 'accounting_entries' AND column_name = 'to_currency'
                    ) THEN
                        ALTER TABLE accounting_entries ADD COLUMN to_currency character varying(50);
                    END IF;
                END $$;
            ");

            migrationBuilder.AlterColumn<long>(
                name: "employee_id",
                table: "account_transfers",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Difference",
                table: "EmployeeJournals",
                type: "numeric",
                nullable: false,
                computedColumnSql: "\"Debit\" - \"Credit\"",
                stored: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeJournals_Date",
                table: "EmployeeJournals",
                column: "Date");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeJournals_Employee_Date",
                table: "EmployeeJournals",
                columns: new[] { "EmployeeId", "Date" });

            migrationBuilder.AddCheckConstraint(
                name: "CK_EmployeeJournals_Deposit",
                table: "EmployeeJournals",
                sql: "((\"IsDeposit\" = FALSE AND COALESCE(\"DepositAmount\",0) = 0) OR (\"IsDeposit\" = TRUE AND COALESCE(\"DepositAmount\",0) > 0))");

            migrationBuilder.AddCheckConstraint(
                name: "CK_EmployeeJournals_OneSide",
                table: "EmployeeJournals",
                sql: "((\"Credit\" > 0 AND \"Debit\" = 0) OR (\"Debit\" > 0 AND \"Credit\" = 0))");

            migrationBuilder.CreateIndex(
                name: "IX_account_transfers_employee_id",
                table: "account_transfers",
                column: "employee_id");

            migrationBuilder.AddForeignKey(
                name: "FK_account_transfers_employees_employee_id",
                table: "account_transfers",
                column: "employee_id",
                principalTable: "employees",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_account_transfers_employees_employee_id",
                table: "account_transfers");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeJournals_Date",
                table: "EmployeeJournals");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeJournals_Employee_Date",
                table: "EmployeeJournals");

            migrationBuilder.DropCheckConstraint(
                name: "CK_EmployeeJournals_Deposit",
                table: "EmployeeJournals");

            migrationBuilder.DropCheckConstraint(
                name: "CK_EmployeeJournals_OneSide",
                table: "EmployeeJournals");

            migrationBuilder.DropIndex(
                name: "IX_account_transfers_employee_id",
                table: "account_transfers");

            migrationBuilder.DropColumn(
                name: "Difference",
                table: "EmployeeJournals");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "EmployeeJournals");

            migrationBuilder.DropColumn(
                name: "DepositAmount",
                table: "EmployeeJournals");

            migrationBuilder.DropColumn(
                name: "IsDeposit",
                table: "EmployeeJournals");

            migrationBuilder.DropColumn(
                name: "amount_in_words",
                table: "accounting_entries");

            migrationBuilder.DropColumn(
                name: "from_currency",
                table: "accounting_entries");

            migrationBuilder.DropColumn(
                name: "fx_equivalent",
                table: "accounting_entries");

            migrationBuilder.DropColumn(
                name: "fx_rate",
                table: "accounting_entries");

            migrationBuilder.DropColumn(
                name: "to_currency",
                table: "accounting_entries");

            migrationBuilder.AddColumn<int>(
                name: "CurrencyId",
                table: "EmployeeJournals",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SourceId",
                table: "EmployeeJournals",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "employee_id",
                table: "account_transfers",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "currency",
                table: "account_transfers",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true);
        }
    }
}
