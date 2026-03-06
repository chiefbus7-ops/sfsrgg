using Microsoft.EntityFrameworkCore.Migrations;

namespace Inspinia.Migrations
{
    public partial class CreateNetworkProvidersTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE TABLE IF NOT EXISTS network_providers (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL UNIQUE,
    display_name VARCHAR(150),
    is_direct BOOLEAN NOT NULL DEFAULT TRUE,
    sort_order INTEGER NOT NULL DEFAULT 0,
    clearing_account_id INTEGER NOT NULL,
    fees_account_id INTEGER NULL,
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    CONSTRAINT fk_network_providers_clearing FOREIGN KEY (clearing_account_id) REFERENCES ""Accounts""(""Id"") ON DELETE RESTRICT,
    CONSTRAINT fk_network_providers_fees FOREIGN KEY (fees_account_id) REFERENCES ""Accounts""(""Id"") ON DELETE RESTRICT
);
");

            migrationBuilder.Sql(@"CREATE UNIQUE INDEX IF NOT EXISTS idx_network_providers_name ON network_providers (name);");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP TABLE IF EXISTS network_providers;");
        }
    }
}
