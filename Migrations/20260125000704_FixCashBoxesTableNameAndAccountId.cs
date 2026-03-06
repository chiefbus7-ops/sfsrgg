using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inspinia.Migrations
{
    /// <inheritdoc />
    public partial class FixCashBoxesTableNameAndAccountId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DO $$
                BEGIN
                    IF EXISTS (
                        SELECT 1 FROM information_schema.tables 
                        WHERE table_name = 'CashBoxes'
                    ) AND NOT EXISTS (
                        SELECT 1 FROM information_schema.tables 
                        WHERE table_name = 'cash_boxes'
                    ) THEN
                        ALTER TABLE ""CashBoxes"" RENAME TO cash_boxes;
                    END IF;

                    IF NOT EXISTS (
                        SELECT 1 FROM information_schema.columns 
                        WHERE table_name = 'cash_boxes' AND column_name = 'AccountId'
                    ) THEN
                        ALTER TABLE cash_boxes ADD COLUMN ""AccountId"" integer NULL;
                    END IF;

                    IF NOT EXISTS (
                        SELECT 1 
                        FROM information_schema.table_constraints 
                        WHERE table_name = 'cash_boxes' AND constraint_type = 'PRIMARY KEY'
                    ) THEN
                        ALTER TABLE cash_boxes ADD CONSTRAINT ""PK_cash_boxes"" PRIMARY KEY (""Id"");
                    END IF;

                    IF NOT EXISTS (
                        SELECT 1 FROM pg_indexes 
                        WHERE tablename = 'cash_boxes' AND indexname = 'idx_cash_boxes_code'
                    ) THEN
                        CREATE INDEX idx_cash_boxes_code ON cash_boxes (""Code"");
                    END IF;

                    IF NOT EXISTS (
                        SELECT 1 FROM pg_indexes 
                        WHERE tablename = 'cash_boxes' AND indexname = 'IX_cash_boxes_AccountId'
                    ) THEN
                        CREATE INDEX ""IX_cash_boxes_AccountId"" ON cash_boxes (""AccountId"");
                    END IF;

                    IF NOT EXISTS (
                        SELECT 1 
                        FROM information_schema.table_constraints 
                        WHERE table_name = 'cash_boxes' AND constraint_name = 'FK_cash_boxes_Accounts_AccountId'
                    ) THEN
                        ALTER TABLE cash_boxes
                        ADD CONSTRAINT ""FK_cash_boxes_Accounts_AccountId""
                        FOREIGN KEY (""AccountId"")
                        REFERENCES ""Accounts"" (""Id"")
                        ON DELETE RESTRICT;
                    END IF;
                END $$;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_cash_boxes_Accounts_AccountId",
                table: "cash_boxes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_cash_boxes",
                table: "cash_boxes");

            migrationBuilder.DropIndex(
                name: "idx_cash_boxes_code",
                table: "cash_boxes");

            migrationBuilder.DropIndex(
                name: "IX_cash_boxes_AccountId",
                table: "cash_boxes");

            migrationBuilder.DropColumn(
                name: "AccountId",
                table: "cash_boxes");

            migrationBuilder.RenameTable(
                name: "cash_boxes",
                newName: "CashBoxes");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CashBoxes",
                table: "CashBoxes",
                column: "Id");
        }
    }
}
