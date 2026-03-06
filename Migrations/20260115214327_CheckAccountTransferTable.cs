using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inspinia.Migrations
{
    /// <inheritdoc />
    public partial class CheckAccountTransferTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
DO $$
BEGIN
    IF EXISTS (SELECT 1 FROM information_schema.tables WHERE table_name='accounts') THEN
        BEGIN
            BEGIN
                ALTER TABLE accounts DROP CONSTRAINT IF EXISTS ""PK_accounts"";
            EXCEPTION WHEN others THEN
                -- ignore
            END;
            IF NOT EXISTS (SELECT 1 FROM information_schema.tables WHERE table_name='journal_sources') THEN
                ALTER TABLE accounts RENAME TO journal_sources;
            END IF;
        END;
    END IF;
END $$ LANGUAGE plpgsql;");

            migrationBuilder.Sql(@"ALTER TABLE customer_journals DROP COLUMN IF EXISTS updated_at;");

            migrationBuilder.AlterColumn<DateTime>(
                name: "transfer_date",
                table: "account_transfers",
                type: "timestamp without time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                table: "account_transfers",
                type: "timestamp without time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.Sql(@"ALTER TABLE account_transfers ADD COLUMN IF NOT EXISTS currency character varying(10);");
            migrationBuilder.Sql(@"ALTER TABLE account_transfers ADD COLUMN IF NOT EXISTS employee_id character varying(100);");

            migrationBuilder.Sql(@"
DO $$
BEGIN
    -- noop to keep migration chain stable
    PERFORM 1;
END $$ LANGUAGE plpgsql;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_journal_sources",
                table: "journal_sources");

            migrationBuilder.DropColumn(
                name: "currency",
                table: "account_transfers");

            migrationBuilder.DropColumn(
                name: "employee_id",
                table: "account_transfers");

            migrationBuilder.RenameTable(
                name: "journal_sources",
                newName: "accounts");

            migrationBuilder.AddColumn<DateTime>(
                name: "updated_at",
                table: "customer_journals",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "transfer_date",
                table: "account_transfers",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone");

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                table: "account_transfers",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone");

            migrationBuilder.AddPrimaryKey(
                name: "PK_accounts",
                table: "accounts",
                column: "Id");
        }
    }
}
